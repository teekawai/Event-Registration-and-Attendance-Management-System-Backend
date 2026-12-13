using Microsoft.EntityFrameworkCore.Storage;
using SEvent.Common.Paging;
using SEvent.Dtos.Certificates;
using SEvent.Entities;

namespace SEvent.Repositories.Certificates;

/// <summary>Sự kiện tối thiểu để kiểm tra quyền và trạng thái.</summary>
public sealed record CertificateEventInfo(int Id, int OrganiserId, EventStatus Status);

/// <summary>Chứng nhận thô, service tự tạo số <c>SEV-{năm}-{id}</c>.</summary>
public sealed record CertificateRow(
    int Id,
    int ParticipantId,
    string ParticipantName,
    int EventId,
    string EventName,
    int OrganiserId,
    string OrganiserName,
    string? Organization,
    DateTimeOffset EventStartAt,
    DateTimeOffset EventEndAt,
    DateTimeOffset IssuedAt);

public interface ICertificateRepository
{
    Task<CertificateEventInfo?> FindEventAsync(int eventId, CancellationToken ct);

    /// <summary>Như <see cref="FindEventAsync"/> nhưng khóa hàng sự kiện tới hết transaction (2 lần cấp cùng lúc chạy lần lượt).</summary>
    Task<CertificateEventInfo?> LockEventAsync(int eventId, CancellationToken ct);

    /// <param name="completed">Sự kiện đã <c>Completed</c>; nếu không thì mọi dòng <c>eligible = false</c>.</param>
    Task<PagedResult<EligibilityItemDto>> ListEligibilityAsync(int eventId, bool completed, EligibilityQuery query, CancellationToken ct);

    /// <summary>BR-34: số người có ≥ 1 lượt <c>Attended</c> trong sự kiện.</summary>
    Task<int> CountAttendeesAsync(int eventId, CancellationToken ct);

    Task<int> CountCertificatesAsync(int eventId, CancellationToken ct);

    /// <summary>BR-35: người có ≥ 1 lượt <c>Attended</c> mà chưa có chứng nhận của sự kiện.</summary>
    Task<List<int>> GetAttendeesWithoutCertificateAsync(int eventId, CancellationToken ct);

    Task<IReadOnlyList<CertificateRow>> ListByParticipantAsync(int participantId, CancellationToken ct);

    Task<CertificateRow?> FindAsync(int id, CancellationToken ct);

    Task AddRangeAsync(IEnumerable<Certificate> certificates, CancellationToken ct);

    Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken ct);
}
