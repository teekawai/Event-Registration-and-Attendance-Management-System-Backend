using SEvent.Common.Auth;
using SEvent.Common.Errors;
using SEvent.Dtos.Events;
using SEvent.Dtos.Sessions;
using SEvent.Entities;
using SEvent.Repositories.Events;
using SEvent.Repositories.Sessions;
using SEvent.Services.Events;
using SEvent.Services.Registrations;

namespace SEvent.Services.Sessions;

public sealed class SessionService(
    ISessionRepository sessions,
    IEventRepository events,
    IEventService eventService,
    IRegistrationService registrations,
    ICurrentUser currentUser,
    TimeProvider time) : ISessionService
{
    // #23 dùng chung phạm vi xem với chi tiết sự kiện #17 (BR-15, FR-PA-03)
    public async Task<IReadOnlyList<EventSessionDto>> ListAsync(int eventId, CancellationToken ct) =>
        (await eventService.GetAsync(eventId, ct)).Sessions;

    public async Task<EventSessionDto> CreateAsync(int eventId, SessionRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);

        var ev = await events.FindAsync(eventId, ct) ?? throw AppException.NotFound("Không tìm thấy sự kiện.");
        currentUser.EnsureOwnerOrAdmin(ev.OrganiserId);
        EnsureEditable(ev);

        // BR-19: khóa địa điểm trong ValidateAsync tới khi lưu, để 2 lần tạo song song không cùng thấy "không trùng"
        await using var transaction = await sessions.BeginTransactionAsync(ct);
        await ValidateAsync(ev, request, exceptSessionId: null, ct);

        var now = time.GetUtcNow();
        var session = new Session
        {
            EventId = eventId,
            Title = request.Title.Trim(),
            VenueId = request.VenueId,
            StartAt = request.StartAt.GetValueOrDefault(),
            EndAt = request.EndAt.GetValueOrDefault(),
            Capacity = request.Capacity,
            CreatedAt = now,
            UpdatedAt = now,
        };
        sessions.Add(session);
        await sessions.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

        return await GetDtoAsync(eventId, session.Id, ct);
    }

    public async Task<EventSessionDto> UpdateAsync(int id, SessionRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);

        await using var transaction = await sessions.BeginTransactionAsync(ct);
        var session = await sessions.LockAsync(id, ct) ?? throw SessionNotFound();
        currentUser.EnsureOwnerOrAdmin(session.Event.OrganiserId);
        EnsureEditable(session.Event);
        await ValidateAsync(session.Event, request, exceptSessionId: id, ct);

        // BR-20: không giảm sức chứa dưới số chỗ đã dùng
        var occupied = await sessions.CountOccupiedAsync(id, ct);
        if (request.Capacity < occupied)
        {
            throw new AppException(
                ErrorCodes.InvalidState, $"Sức chứa không được nhỏ hơn số lượt đã xác nhận và có mặt ({occupied}).");
        }

        var grew = request.Capacity > session.Capacity;
        session.Title = request.Title.Trim();
        session.VenueId = request.VenueId;
        session.StartAt = request.StartAt.GetValueOrDefault();
        session.EndAt = request.EndAt.GetValueOrDefault();
        session.Capacity = request.Capacity;
        session.UpdatedAt = time.GetUtcNow();
        await sessions.SaveChangesAsync(ct);

        // BR-20, BR-23: tăng sức chứa thì đẩy danh sách chờ, cùng transaction và khóa phiên
        if (grew)
        {
            await registrations.PromoteWaitlistAsync(id, ct);
        }

        await transaction.CommitAsync(ct);
        return await GetDtoAsync(session.EventId, id, ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var session = await sessions.FindAsync(id, ct) ?? throw SessionNotFound();
        currentUser.EnsureOwnerOrAdmin(session.Event.OrganiserId);
        EnsureEditable(session.Event);

        // BR-21: chỉ xóa phiên chưa có lượt đăng ký nào, kể cả đã hủy
        if (await sessions.HasRegistrationsAsync(id, ct))
        {
            throw new AppException(ErrorCodes.Conflict, "Phiên đã có lượt đăng ký nên không xóa được.");
        }

        sessions.Remove(session);
        await sessions.SaveChangesAsync(ct);
    }

    // BR-17: chỉ thêm/sửa/xóa phiên khi sự kiện Draft hoặc Published
    private static void EnsureEditable(Event ev)
    {
        if (ev.Status is not (EventStatus.Draft or EventStatus.Published))
        {
            throw new AppException(
                ErrorCodes.InvalidState, "Chỉ thêm, sửa, xóa phiên khi sự kiện ở trạng thái Draft hoặc Published.");
        }
    }

    private async Task ValidateAsync(Event ev, SessionRequest request, int? exceptSessionId, CancellationToken ct)
    {
        var startAt = request.StartAt.GetValueOrDefault();
        var endAt = request.EndAt.GetValueOrDefault();

        // BR-18: startAt < endAt và nằm trọn trong khoảng sự kiện
        if (startAt >= endAt)
        {
            throw Invalid("endAt", "Thời gian kết thúc phải sau thời gian bắt đầu.");
        }

        if (startAt < ev.StartAt || endAt > ev.EndAt)
        {
            throw Invalid("startAt", "Phiên phải nằm trong khoảng thời gian của sự kiện.");
        }

        // BR-19: capacity ≤ sức chứa địa điểm chưa xóa; khóa địa điểm trước khi kiểm tra trùng giờ
        var venueCapacity = await sessions.LockVenueCapacityAsync(request.VenueId, ct)
            ?? throw AppException.NotFound("Không tìm thấy địa điểm.");
        if (request.Capacity > venueCapacity)
        {
            throw Invalid("capacity", $"Sức chứa không được vượt sức chứa địa điểm ({venueCapacity}).");
        }

        // BR-19: không trùng giờ với phiên khác cùng địa điểm (khoảng nửa mở)
        if (await sessions.HasVenueConflictAsync(request.VenueId, startAt, endAt, exceptSessionId, ct))
        {
            throw new AppException(ErrorCodes.ScheduleConflict, "Địa điểm đã có phiên khác trùng giờ.");
        }
    }

    private async Task<EventSessionDto> GetDtoAsync(int eventId, int sessionId, CancellationToken ct)
    {
        var detail = await events.GetDetailAsync(eventId, ct) ?? throw AppException.NotFound("Không tìm thấy sự kiện.");
        return detail.Sessions.Single(s => s.Id == sessionId);
    }

    private static AppException SessionNotFound() => AppException.NotFound("Không tìm thấy phiên.");

    private static AppException Invalid(string field, string message) =>
        new(ErrorCodes.ValidationFailed, message, new Dictionary<string, string[]> { [field] = [message] });
}
