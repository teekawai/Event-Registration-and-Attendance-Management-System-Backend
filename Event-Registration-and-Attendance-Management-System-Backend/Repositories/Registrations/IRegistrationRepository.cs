using Microsoft.EntityFrameworkCore.Storage;
using SEvent.Common.Paging;
using SEvent.Dtos.Registrations;
using SEvent.Entities;

namespace SEvent.Repositories.Registrations;

/// <summary>Truy vấn lượt đăng ký, danh sách chờ (FR-PA-04..06, FR-OR-06..08).</summary>
public interface IRegistrationRepository
{
    Task<RegistrationSessionInfo?> FindSessionAsync(int sessionId, CancellationToken ct);

    /// <summary>Khóa hàng phiên tới hết transaction (BR-22): 2 request cùng phiên chạy lần lượt.</summary>
    Task<RegistrationSessionInfo?> LockSessionAsync(int sessionId, CancellationToken ct);

    Task<int?> FindSessionIdAsync(int registrationId, CancellationToken ct);

    Task<bool> HasActiveRegistrationAsync(int sessionId, int participantId, CancellationToken ct);

    /// <summary>Tên phiên khác mà người dùng đang <c>Confirmed</c>/<c>Waitlisted</c> và trùng giờ (BR-22 mục 4), <c>null</c> nếu không có.</summary>
    Task<string?> FindConflictingSessionTitleAsync(
        int participantId, int sessionId, DateTimeOffset startAt, DateTimeOffset endAt, CancellationToken ct);

    /// <summary>Số chỗ đã dùng: <c>Confirmed</c> + <c>Attended</c> (BR-22 mục 5).</summary>
    Task<int> CountOccupiedAsync(int sessionId, CancellationToken ct);

    Task<bool> CodeExistsAsync(string code, CancellationToken ct);

    /// <summary>BR-24: số lượt <c>Waitlisted</c> đăng ký sớm hơn + 1.</summary>
    Task<int> GetWaitlistPositionAsync(int sessionId, DateTimeOffset registeredAt, int id, CancellationToken ct);

    /// <summary>Lượt đăng ký có theo dõi thay đổi, để hủy.</summary>
    Task<Registration?> FindTrackedAsync(int id, CancellationToken ct);

    /// <summary>Tối đa <paramref name="take"/> lượt chờ đầu danh sách, có theo dõi thay đổi (BR-23).</summary>
    Task<List<Registration>> GetWaitlistHeadAsync(int sessionId, int take, CancellationToken ct);

    Task AddAsync(Registration registration, CancellationToken ct);

    Task SaveChangesAsync(CancellationToken ct);

    Task<PagedResult<MyRegistrationItemDto>> ListByParticipantAsync(
        int participantId, MyRegistrationQuery query, DateTimeOffset now, CancellationToken ct);

    Task<PagedResult<SessionRegistrationItemDto>> ListBySessionAsync(
        int sessionId, SessionRegistrationQuery query, IReadOnlyCollection<RegistrationStatus>? defaultStatuses, CancellationToken ct);

    Task<RegistrationDetailRow?> FindDetailAsync(int id, CancellationToken ct);

    Task<IReadOnlyList<RegistrationHistoryDto>> GetHistoryAsync(int registrationId, CancellationToken ct);

    Task<IReadOnlyList<WaitlistItemDto>> ListWaitlistAsync(int sessionId, CancellationToken ct);

    Task<bool> IsStaffOfEventAsync(int eventId, int userId, CancellationToken ct);

    Task<bool> IsSpeakerOfSessionAsync(int sessionId, int userId, CancellationToken ct);

    Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken ct);
}

/// <summary>Phiên kèm thông tin sự kiện cần cho BR-22, BR-23, BR-04.</summary>
public sealed record RegistrationSessionInfo(
    int Id,
    string Title,
    DateTimeOffset StartAt,
    DateTimeOffset EndAt,
    int Capacity,
    int EventId,
    EventStatus EventStatus,
    DateTimeOffset RegistrationDeadline,
    int OrganiserId);

/// <summary>Lượt đăng ký cho #39, chưa kèm lịch sử.</summary>
public sealed record RegistrationDetailRow(
    int Id,
    string Code,
    RegistrationStatus Status,
    RegistrationSource Source,
    int? WaitlistPosition,
    DateTimeOffset RegisteredAt,
    DateTimeOffset? CheckInAt,
    RegistrationParticipantDto Participant,
    RegistrationSessionDto Session,
    RegistrationEventDto Event,
    int OrganiserId);
