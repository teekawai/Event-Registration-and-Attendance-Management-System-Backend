using SEvent.Common.Auth;
using SEvent.Common.Errors;
using SEvent.Common.Paging;
using SEvent.Dtos.Events;
using SEvent.Entities;
using SEvent.Repositories.Events;

namespace SEvent.Services.Events;

public sealed class EventService(IEventRepository events, ICurrentUser currentUser, TimeProvider time) : IEventService
{
    private const string CancelledByEventNote = "Sự kiện bị hủy";
    private const string AutoAbsentNote = "Tự chốt điểm danh khi hoàn tất sự kiện";
    private const int StatusNoteMaxLength = 500; // event_status_history.note

    // BR-15: sự kiện công khai
    private static readonly EventStatus[] PublicStatuses =
        [EventStatus.Published, EventStatus.RegistrationClosed, EventStatus.Completed];

    // Sơ đồ trạng thái sự kiện (01-business-rules.md mục 2)
    private static readonly Dictionary<EventStatus, EventStatus[]> Transitions = new()
    {
        [EventStatus.Draft] = [EventStatus.Published, EventStatus.Cancelled],
        [EventStatus.Published] = [EventStatus.RegistrationClosed, EventStatus.Cancelled],
        [EventStatus.RegistrationClosed] = [EventStatus.Completed, EventStatus.Cancelled],
    };

    public Task<PagedResult<EventListItemDto>> ListAsync(EventQuery query, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(query);

        // Admin thấy mọi sự kiện; Organiser thấy mọi sự kiện của mình và sự kiện công khai của người khác;
        // còn lại chỉ sự kiện công khai (BR-15)
        if (currentUser.IsAdmin)
        {
            return events.ListAsync(query, null, query.OrganiserId, null, ct);
        }

        if (currentUser.IsInRole(Role.Organiser))
        {
            return events.ListAsync(query, PublicStatuses, null, currentUser.Id, ct);
        }

        return events.ListAsync(query, PublicStatuses, null, null, ct);
    }

    public async Task<EventDetailDto> GetAsync(int id, CancellationToken ct)
    {
        var detail = await events.GetDetailAsync(id, ct) ?? throw EventNotFound();
        if (PublicStatuses.Contains(detail.Status) || currentUser.IsAdmin)
        {
            return detail;
        }

        // BR-04: Organiser khác → 403; khách và role khác không được biết sự kiện chưa công khai tồn tại (FR-PA-03 1a)
        if (currentUser.IsInRole(Role.Organiser))
        {
            currentUser.EnsureOwnerOrAdmin(detail.Organiser.Id);
            return detail;
        }

        throw EventNotFound();
    }

    public async Task<EventDetailDto> CreateAsync(CreateEventRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);

        var now = time.GetUtcNow();
        var startAt = request.StartAt.GetValueOrDefault();
        var endAt = request.EndAt.GetValueOrDefault();
        var deadline = request.RegistrationDeadline.GetValueOrDefault();

        // BR-10: khi tạo mới, startAt phải ở tương lai
        if (startAt <= now)
        {
            throw Invalid("startAt", "Thời gian bắt đầu phải ở tương lai.");
        }

        ValidateTimes(startAt, endAt, deadline);
        await EnsureCategoryAsync(request.CategoryId, ct);
        await EnsureOrganiserAsync(request.OrganiserId, ct);

        var entity = new Event
        {
            Name = request.Name.Trim(),
            Description = request.Description,
            CategoryId = request.CategoryId,
            OrganiserId = request.OrganiserId,
            StartAt = startAt,
            EndAt = endAt,
            RegistrationDeadline = deadline,
            Status = EventStatus.Draft,
            CreatedAt = now,
            UpdatedAt = now,
        };

        // BR-14: ghi lịch sử null → Draft cùng lần lưu với sự kiện
        entity.StatusHistory.Add(new EventStatusHistory
        {
            FromStatus = null,
            ToStatus = EventStatus.Draft,
            ChangedById = currentUser.Id,
            ChangedAt = now,
        });
        events.Add(entity);
        await events.SaveChangesAsync(ct);

        return await GetDetailOrThrowAsync(entity.Id, ct);
    }

    public async Task<EventDetailDto> UpdateAsync(int id, UpdateEventRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);

        var entity = await FindOwnedAsync(id, ct);

        // BR-11: chỉ sửa khi Draft hoặc Published
        if (entity.Status is not (EventStatus.Draft or EventStatus.Published))
        {
            throw InvalidState("Chỉ sửa được sự kiện ở trạng thái Draft hoặc Published.");
        }

        var startAt = request.StartAt.GetValueOrDefault();
        var endAt = request.EndAt.GetValueOrDefault();
        var deadline = request.RegistrationDeadline.GetValueOrDefault();
        ValidateTimes(startAt, endAt, deadline);

        // BR-11, BR-18: không đổi thời gian làm phiên nằm ngoài khoảng sự kiện (áp dụng cả Draft lẫn Published)
        if ((startAt != entity.StartAt || endAt != entity.EndAt)
            && await events.HasSessionOutsideAsync(id, startAt, endAt, ct))
        {
            throw InvalidState("Thời gian mới làm có phiên nằm ngoài khoảng thời gian sự kiện.");
        }

        if (request.CategoryId != entity.CategoryId)
        {
            await EnsureCategoryAsync(request.CategoryId, ct);
        }

        // FR-OR-01 3c: chỉ Admin đổi Organiser, Organiser gửi lên thì bỏ qua
        if (currentUser.IsAdmin && request.OrganiserId is { } organiserId && organiserId != entity.OrganiserId)
        {
            await EnsureOrganiserAsync(organiserId, ct);
            entity.OrganiserId = organiserId;
        }

        entity.Name = request.Name.Trim();
        entity.Description = request.Description;
        entity.CategoryId = request.CategoryId;
        entity.StartAt = startAt;
        entity.EndAt = endAt;
        entity.RegistrationDeadline = deadline;
        entity.UpdatedAt = time.GetUtcNow();
        await events.SaveChangesAsync(ct);

        return await GetDetailOrThrowAsync(id, ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var entity = await events.FindForDeleteAsync(id, ct) ?? throw EventNotFound();

        // BR-13: chỉ xóa cứng sự kiện Draft, xóa kèm phiên và gán Staff/Speaker
        if (entity.Status != EventStatus.Draft)
        {
            throw InvalidState("Chỉ xóa được sự kiện ở trạng thái Draft. Sự kiện đã công bố chỉ có thể hủy.");
        }

        events.Remove(entity);
        await events.SaveChangesAsync(ct);
    }

    public async Task<EventDetailDto> ChangeStatusAsync(int id, ChangeEventStatusRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);

        var entity = await FindOwnedAsync(id, ct);
        var toStatus = request.ToStatus.GetValueOrDefault();
        var note = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim();
        var now = time.GetUtcNow();

        if (!Transitions.TryGetValue(entity.Status, out var allowed) || !allowed.Contains(toStatus))
        {
            throw InvalidState($"Không chuyển được sự kiện từ {entity.Status} sang {toStatus}.");
        }

        // BR-29, BR-27: đổi trạng thái, khóa và chuyển lượt đăng ký, ghi lịch sử chạy trong 1 transaction
        return await events.InTransactionAsync(() => ApplyStatusAsync(id, entity, toStatus, note, now, ct), ct);
    }

    private async Task<EventDetailDto> ApplyStatusAsync(
        int id, Event entity, EventStatus toStatus, string? note, DateTimeOffset now, CancellationToken ct)
    {
        switch (toStatus)
        {
            case EventStatus.Published:
                if (!await events.HasSessionsAsync(id, ct))
                {
                    throw InvalidState("Sự kiện cần ít nhất 1 phiên trước khi công bố.");
                }

                if (entity.RegistrationDeadline <= now)
                {
                    throw InvalidState("Hạn đăng ký đã qua, hãy sửa hạn đăng ký trước khi công bố.");
                }

                break;
            case EventStatus.Completed when now < entity.EndAt:
                throw InvalidState("Chưa tới thời gian kết thúc sự kiện.");
            case EventStatus.Completed:
                // BR-29: hoàn tất sự kiện thì tự chốt điểm danh, mọi lượt Confirmed còn lại → Absent, cùng lần lưu
                var absent = await MoveRegistrationsAsync(
                    id, [RegistrationStatus.Confirmed], RegistrationStatus.Absent, AutoAbsentNote, now, ct);
                if (absent > 0)
                {
                    var auto = $"Tự chốt điểm danh: {absent} lượt chưa check-in chuyển thành Vắng.";
                    note = note is null
                        ? auto
                        : $"{note[..Math.Min(note.Length, StatusNoteMaxLength - auto.Length - 3)]} ({auto})";
                }

                break;
            case EventStatus.Cancelled:
                if (note is null)
                {
                    throw Invalid("note", "Cần nhập lý do hủy sự kiện.");
                }

                // BR-16: hủy mọi lượt Confirmed/Waitlisted của sự kiện, ghi lịch sử, cùng lần lưu
                await MoveRegistrationsAsync(
                    id, [RegistrationStatus.Confirmed, RegistrationStatus.Waitlisted],
                    RegistrationStatus.Cancelled, CancelledByEventNote, now, ct);
                break;
        }

        // BR-14: đổi trạng thái và ghi lịch sử trong cùng 1 lần lưu
        entity.StatusHistory.Add(new EventStatusHistory
        {
            FromStatus = entity.Status,
            ToStatus = toStatus,
            ChangedById = currentUser.Id,
            ChangedAt = now,
            Note = note,
        });
        entity.Status = toStatus;
        entity.UpdatedAt = now;
        await events.SaveChangesAsync(ct);

        return await GetDetailOrThrowAsync(id, ct);
    }

    public async Task<IReadOnlyList<EventStatusHistoryDto>> GetStatusHistoryAsync(int id, CancellationToken ct)
    {
        await FindOwnedAsync(id, ct);
        return await events.GetStatusHistoryAsync(id, ct);
    }

    // Chuyển các lượt đăng ký của sự kiện sang trạng thái mới kèm lịch sử (BR-16, BR-29); trả về số lượt đã chuyển
    private async Task<int> MoveRegistrationsAsync(
        int eventId, RegistrationStatus[] from, RegistrationStatus to, string note, DateTimeOffset now, CancellationToken ct)
    {
        var registrations = await events.GetRegistrationsAsync(eventId, from, ct);
        foreach (var registration in registrations)
        {
            events.AddRegistrationHistory(new RegistrationStatusHistory
            {
                RegistrationId = registration.Id,
                FromStatus = registration.Status,
                ToStatus = to,
                ChangedById = currentUser.Id,
                ChangedAt = now,
                Note = note,
            });
            registration.Status = to;
            registration.UpdatedAt = now;
        }

        return registrations.Count;
    }

    // BR-04: không tồn tại → 404, không phải chủ sở hữu → 403, Admin vượt qua
    private async Task<Event> FindOwnedAsync(int id, CancellationToken ct)
    {
        var entity = await events.FindAsync(id, ct) ?? throw EventNotFound();
        currentUser.EnsureOwnerOrAdmin(entity.OrganiserId);
        return entity;
    }

    private async Task<EventDetailDto> GetDetailOrThrowAsync(int id, CancellationToken ct) =>
        await events.GetDetailAsync(id, ct) ?? throw EventNotFound();

    private async Task EnsureCategoryAsync(int categoryId, CancellationToken ct)
    {
        if (!await events.CategoryExistsAsync(categoryId, ct))
        {
            throw AppException.NotFound("Không tìm thấy loại sự kiện.");
        }
    }

    private async Task EnsureOrganiserAsync(int organiserId, CancellationToken ct)
    {
        if (!await events.IsOrganiserAsync(organiserId, ct))
        {
            throw AppException.NotFound("Không tìm thấy Organiser.");
        }
    }

    // BR-10: startAt < endAt, registrationDeadline ≤ startAt
    private static void ValidateTimes(DateTimeOffset startAt, DateTimeOffset endAt, DateTimeOffset deadline)
    {
        if (startAt >= endAt)
        {
            throw Invalid("endAt", "Thời gian kết thúc phải sau thời gian bắt đầu.");
        }

        if (deadline > startAt)
        {
            throw Invalid("registrationDeadline", "Hạn đăng ký không được sau thời gian bắt đầu.");
        }
    }

    private static AppException EventNotFound() => AppException.NotFound("Không tìm thấy sự kiện.");

    private static AppException InvalidState(string message) => new(ErrorCodes.InvalidState, message);

    private static AppException Invalid(string field, string message) =>
        new(ErrorCodes.ValidationFailed, message, new Dictionary<string, string[]> { [field] = [message] });
}
