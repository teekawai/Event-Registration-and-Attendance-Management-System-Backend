using SEvent.Common.Paging;
using SEvent.Dtos.Reports;
using SEvent.Entities;

namespace SEvent.Services.Reports;

/// <summary>Báo cáo và dashboard (FR-AD-08, FR-AD-09, FR-OR-16, FR-OR-17).</summary>
public interface IReportService
{
    Task<ReportSummaryDto> GetSummaryAsync(ReportQuery query, CancellationToken ct);

    Task<IReadOnlyList<ReportTrendPointDto>> GetTrendAsync(ReportQuery query, CancellationToken ct);

    Task<PagedResult<ReportDetailItemDto>> ListDetailsAsync(
        ReportQuery query, int? groupId, RegistrationStatus? status, PagedRequest paging, CancellationToken ct);

    Task<ReportFileDto> ExportAsync(ReportQuery query, ReportFormat format, CancellationToken ct);
}
