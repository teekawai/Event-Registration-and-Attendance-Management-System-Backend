using SEvent.Common.Paging;
using SEvent.Dtos.Reports;
using SEvent.Entities;

namespace SEvent.Repositories.Reports;

/// <summary>Truy vấn báo cáo #53–#56 (report-spec.md). Chỉ đọc.</summary>
public interface IReportRepository
{
    /// <summary><c>organiser_id</c> của sự kiện, <c>null</c> nếu sự kiện không tồn tại.</summary>
    Task<int?> FindEventOrganiserIdAsync(int eventId, CancellationToken ct);

    /// <summary>Các phiên trong phạm vi (report-spec.md mục 1) kèm số đếm theo trạng thái và tổng điểm đánh giá.</summary>
    Task<List<ReportSessionRow>> ListSessionsAsync(ReportScope scope, CancellationToken ct);

    /// <summary>Số chứng nhận theo sự kiện.</summary>
    Task<Dictionary<int, int>> CountCertificatesAsync(IReadOnlyCollection<int> eventIds, CancellationToken ct);

    /// <summary><c>registered_at</c> của mọi lượt (kể cả <c>Cancelled</c>) của các phiên trong phạm vi.</summary>
    Task<List<DateTimeOffset>> ListRegisteredAtAsync(ReportScope scope, CancellationToken ct);

    /// <summary>
    /// Lượt đăng ký của các phiên trong phạm vi, lọc theo nhóm và trạng thái;
    /// <paramref name="status"/> <c>null</c> = mọi trạng thái trừ <c>Cancelled</c>.
    /// </summary>
    Task<PagedResult<ReportDetailItemDto>> ListDetailsAsync(
        ReportScope scope, ReportGroupBy groupBy, int? groupId, RegistrationStatus? status, PagedRequest paging, CancellationToken ct);
}

/// <summary>
/// Phạm vi đã tính xong: phiên có <c>start_at</c> trong <c>[StartFrom, StartBefore)</c>.
/// <see cref="OrganiserId"/> khác <c>null</c> thì chỉ lấy sự kiện của Organiser đó.
/// </summary>
public sealed record ReportScope(
    DateTimeOffset StartFrom,
    DateTimeOffset StartBefore,
    int? CategoryId,
    int? EventId,
    int? SessionId,
    int? OrganiserId);

/// <summary>Một phiên trong phạm vi, đủ để gom nhóm và tính KPI.</summary>
public sealed record ReportSessionRow(
    int SessionId,
    string SessionTitle,
    DateTimeOffset StartAt,
    int Capacity,
    int EventId,
    string EventName,
    int CategoryId,
    string CategoryName,
    int Confirmed,
    int Waitlisted,
    int Cancelled,
    int Attended,
    int Absent,
    int RatingSum,
    int RatingCount);
