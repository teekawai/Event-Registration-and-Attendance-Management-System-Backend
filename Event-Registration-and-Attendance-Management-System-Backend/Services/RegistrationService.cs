using System.Security.Cryptography;
using SEvent.Common.Auth;
using SEvent.Common.Errors;
using SEvent.Common.Paging;
using SEvent.Dtos.Registrations;
using SEvent.Entities;
using SEvent.Repositories;

namespace SEvent.Services;

public sealed class RegistrationService(
    IRegistrationRepository registrations, ICurrentUser currentUser, TimeProvider time) : IRegistrationService
{
    /// <summary>BR-26: bỏ 0 O 1 I cho dễ đọc.</summary>
    public const string CodeAlphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    public const int CodeLength = 8;

    /// <summary>BR-23: ghi chú lịch sử khi hệ thống đẩy người chờ lên.</summary>
    public const string PromotedNote = "Tự động xác nhận từ danh sách chờ";

    // FR-ST-02: Staff mặc định không thấy lượt Waitlisted/Cancelled
    private static readonly RegistrationStatus[] StaffDefaultStatuses =
        [RegistrationStatus.Confirmed, RegistrationStatus.Attended, RegistrationStatus.Absent];

    public static string GenerateCode() => RandomNumberGenerator.GetString(CodeAlphabet, CodeLength);

    public async Task<RegistrationResultDto> RegisterAsync(int sessionId, CancellationToken ct)
    {
        var participantId = currentUser.Id;
        await using var transaction = await registrations.BeginTransactionAsync(ct);

        // BR-22: khóa hàng phiên để 2 người không cùng lấy chỗ cuối
        var session = await registrations.LockSessionAsync(sessionId, ct) ?? throw SessionNotFound();
        var now = time.GetUtcNow();

        // BR-22 mục 1
        if (session.EventStatus != EventStatus.Published)
        {
            throw new AppException(ErrorCodes.RegistrationClosed, "Sự kiện không mở đăng ký.");
        }

        // BR-22 mục 2
        if (now >= session.RegistrationDeadline || now >= session.StartAt)
        {
            throw new AppException(ErrorCodes.RegistrationClosed, "Đã hết hạn đăng ký phiên này.");
        }

        // BR-22 mục 3; unique index ux_registrations_active là lưới an toàn
        if (await registrations.HasActiveRegistrationAsync(sessionId, participantId, ct))
        {
            throw new AppException(ErrorCodes.AlreadyRegistered, "Bạn đã đăng ký phiên này.");
        }

        // BR-22 mục 4
        var conflict = await registrations.FindConflictingSessionTitleAsync(
            participantId, sessionId, session.StartAt, session.EndAt, ct);
        if (conflict is not null)
        {
            throw new AppException(ErrorCodes.ScheduleConflict, $"Trùng giờ với phiên \"{conflict}\" bạn đã đăng ký.");
        }

        // BR-22 mục 5: còn chỗ thì Confirmed, hết chỗ thì Waitlisted
        var occupied = await registrations.CountOccupiedAsync(sessionId, ct);
        var status = occupied < session.Capacity ? RegistrationStatus.Confirmed : RegistrationStatus.Waitlisted;

        var registration = new Registration
        {
            Code = await NewUniqueCodeAsync(ct),
            SessionId = sessionId,
            ParticipantId = participantId,
            Status = status,
            Source = RegistrationSource.Web,
            RegisteredAt = now,
            UpdatedAt = now,
        };

        // BR-27: ghi lịch sử lúc tạo (null → status), cùng transaction
        registration.StatusHistory.Add(new RegistrationStatusHistory
        {
            FromStatus = null,
            ToStatus = status,
            ChangedById = participantId,
            ChangedAt = now,
        });
        await registrations.AddAsync(registration, ct);
        await transaction.CommitAsync(ct);

        return await ToResultAsync(registration, ct);
    }

    public async Task<RegistrationResultDto> CancelAsync(int id, CancellationToken ct)
    {
        await using var transaction = await registrations.BeginTransactionAsync(ct);

        var sessionId = await registrations.FindSessionIdAsync(id, ct) ?? throw RegistrationNotFound();

        // Khóa phiên như lúc đăng ký: chỗ được giải phóng không bị request khác lấy giữa chừng (BR-23)
        var session = await registrations.LockSessionAsync(sessionId, ct) ?? throw SessionNotFound();
        var registration = await registrations.FindTrackedAsync(id, ct) ?? throw RegistrationNotFound();

        // BR-25: chỉ chủ lượt đăng ký
        if (registration.ParticipantId != currentUser.Id)
        {
            throw AppException.Forbidden("Bạn chỉ hủy được lượt đăng ký của mình.");
        }

        // BR-25: chỉ Confirmed/Waitlisted và trước khi phiên bắt đầu
        var now = time.GetUtcNow();
        var from = registration.Status;
        if (from is not (RegistrationStatus.Confirmed or RegistrationStatus.Waitlisted) || now >= session.StartAt)
        {
            throw new AppException(ErrorCodes.InvalidState, "Không thể hủy lượt đăng ký này.");
        }

        // BR-25: hủy không xóa bản ghi; BR-27: ghi lịch sử
        ChangeStatus(registration, RegistrationStatus.Cancelled, currentUser.Id, note: null, now);
        await registrations.SaveChangesAsync(ct);

        // BR-23: chỉ lượt Confirmed bị hủy mới giải phóng chỗ
        if (from == RegistrationStatus.Confirmed)
        {
            await PromoteWaitlistAsync(session, now, ct);
        }

        await transaction.CommitAsync(ct);
        return await ToResultAsync(registration, ct);
    }

    public Task<PagedResult<MyRegistrationItemDto>> ListMineAsync(MyRegistrationQuery query, CancellationToken ct) =>
        registrations.ListByParticipantAsync(currentUser.Id, query, time.GetUtcNow(), ct);

    public async Task<PagedResult<SessionRegistrationItemDto>> ListBySessionAsync(
        int sessionId, SessionRegistrationQuery query, CancellationToken ct)
    {
        var session = await registrations.FindSessionAsync(sessionId, ct) ?? throw SessionNotFound();

        // BR-04: Admin, Organiser chủ sự kiện, Speaker của phiên xem đủ; Staff của sự kiện xem theo FR-ST-02
        var fullView = currentUser.IsAdmin
            || (currentUser.IsInRole(Role.Organiser) && session.OrganiserId == currentUser.Id)
            || (currentUser.IsInRole(Role.Speaker) && await registrations.IsSpeakerOfSessionAsync(sessionId, currentUser.Id, ct));
        if (!fullView
            && !(currentUser.IsInRole(Role.Staff) && await registrations.IsStaffOfEventAsync(session.EventId, currentUser.Id, ct)))
        {
            throw AppException.Forbidden();
        }

        return await registrations.ListBySessionAsync(sessionId, query, fullView ? null : StaffDefaultStatuses, ct);
    }

    public async Task<RegistrationDetailDto> GetAsync(int id, CancellationToken ct)
    {
        var row = await registrations.FindDetailAsync(id, ct) ?? throw RegistrationNotFound();

        // BR-04: Admin, chủ lượt đăng ký, Organiser chủ sự kiện, Staff được gán vào sự kiện
        var allowed = currentUser.IsAdmin
            || row.Participant.Id == currentUser.Id
            || (currentUser.IsInRole(Role.Organiser) && row.OrganiserId == currentUser.Id)
            || (currentUser.IsInRole(Role.Staff) && await registrations.IsStaffOfEventAsync(row.Event.Id, currentUser.Id, ct));
        if (!allowed)
        {
            throw AppException.Forbidden();
        }

        var history = await registrations.GetHistoryAsync(id, ct);
        return new RegistrationDetailDto(
            row.Id, row.Code, row.Status, row.Source, row.WaitlistPosition, row.RegisteredAt, row.CheckInAt,
            row.Participant, row.Session, row.Event, history);
    }

    public async Task<IReadOnlyList<WaitlistItemDto>> ListWaitlistAsync(int sessionId, CancellationToken ct)
    {
        var session = await registrations.FindSessionAsync(sessionId, ct) ?? throw SessionNotFound();
        currentUser.EnsureOwnerOrAdmin(session.OrganiserId);
        return await registrations.ListWaitlistAsync(sessionId, ct);
    }

    public async Task PromoteWaitlistAsync(int sessionId, CancellationToken ct)
    {
        var session = await registrations.FindSessionAsync(sessionId, ct) ?? throw SessionNotFound();
        await PromoteWaitlistAsync(session, time.GetUtcNow(), ct);
    }

    /// <summary>
    /// BR-23: đẩy người chờ sớm nhất lên <c>Confirmed</c> tới khi hết chỗ hoặc hết người chờ.
    /// Gọi trong transaction đang giữ khóa phiên.
    /// </summary>
    private async Task PromoteWaitlistAsync(RegistrationSessionInfo session, DateTimeOffset now, CancellationToken ct)
    {
        // BR-23: chỉ khi sự kiện Published/RegistrationClosed và phiên chưa bắt đầu
        if (session.EventStatus is not (EventStatus.Published or EventStatus.RegistrationClosed) || now >= session.StartAt)
        {
            return;
        }

        var free = session.Capacity - await registrations.CountOccupiedAsync(session.Id, ct);
        if (free <= 0)
        {
            return;
        }

        foreach (var waiting in await registrations.GetWaitlistHeadAsync(session.Id, free, ct))
        {
            // BR-23: người đổi = hệ thống (null)
            ChangeStatus(waiting, RegistrationStatus.Confirmed, changedById: null, PromotedNote, now);
        }

        await registrations.SaveChangesAsync(ct);
    }

    private static void ChangeStatus(
        Registration registration, RegistrationStatus to, int? changedById, string? note, DateTimeOffset now)
    {
        registration.StatusHistory.Add(new RegistrationStatusHistory
        {
            FromStatus = registration.Status,
            ToStatus = to,
            ChangedById = changedById,
            ChangedAt = now,
            Note = note,
        });
        registration.Status = to;
        registration.UpdatedAt = now;
    }

    private async Task<string> NewUniqueCodeAsync(CancellationToken ct)
    {
        // BR-26: 32^8 mã nên gần như không trùng; vẫn kiểm tra, unique index là lưới an toàn
        string code;
        do
        {
            code = GenerateCode();
        }
        while (await registrations.CodeExistsAsync(code, ct));

        return code;
    }

    private async Task<RegistrationResultDto> ToResultAsync(Registration registration, CancellationToken ct)
    {
        int? position = registration.Status == RegistrationStatus.Waitlisted
            ? await registrations.GetWaitlistPositionAsync(registration.SessionId, registration.RegisteredAt, registration.Id, ct)
            : null;
        return new RegistrationResultDto(
            registration.Id, registration.Code, registration.SessionId, registration.Status, position, registration.RegisteredAt);
    }

    private static AppException SessionNotFound() => AppException.NotFound("Không tìm thấy phiên.");

    private static AppException RegistrationNotFound() => AppException.NotFound("Không tìm thấy lượt đăng ký.");
}
