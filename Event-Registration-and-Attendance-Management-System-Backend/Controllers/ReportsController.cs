using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEvent.Common.Auth;
using SEvent.Common.Paging;
using SEvent.Dtos.Reports;
using SEvent.Entities;
using SEvent.Services;

namespace SEvent.Controllers;

/// <summary>Báo cáo: endpoint #53–#56 trong api-contract.md (report-spec.md).</summary>
[ApiController]
[Route("api/reports")]
[Produces("application/json")]
[Authorize(Roles = AppRoles.AdminOrOrganiser)]
public sealed class ReportsController(IReportService reports) : ControllerBase
{
    /// <summary>#53 KPI và bảng tổng hợp theo nhóm.</summary>
    [HttpGet("summary")]
    [ProducesResponseType<ReportSummaryDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public Task<ReportSummaryDto> Summary([FromQuery] ReportQuery query, CancellationToken ct) =>
        reports.GetSummaryAsync(query, ct);

    /// <summary>#54 Số lượt đăng ký mới theo ngày.</summary>
    [HttpGet("trend")]
    [ProducesResponseType<IReadOnlyList<ReportTrendPointDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public Task<IReadOnlyList<ReportTrendPointDto>> Trend([FromQuery] ReportQuery query, CancellationToken ct) =>
        reports.GetTrendAsync(query, ct);

    /// <summary>#55 Drill-down: các lượt tạo nên một con số của bảng; sắp theo <c>registeredAt</c>.</summary>
    [HttpGet("details")]
    [ProducesResponseType<PagedResult<ReportDetailItemDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public Task<PagedResult<ReportDetailItemDto>> Details(
        [FromQuery] ReportQuery query,
        [FromQuery] PagedRequest paging,
        int? groupId,
        [EnumDataType(typeof(RegistrationStatus), ErrorMessage = "Trạng thái không hợp lệ.")] RegistrationStatus? status,
        CancellationToken ct) =>
        reports.ListDetailsAsync(query, groupId, status, paging, ct);

    /// <summary>#56 Xuất bảng tổng hợp ra CSV (UTF-8 có BOM) hoặc XML.</summary>
    [HttpGet("export")]
    [Produces("text/csv", "application/xml", "application/problem+json")]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Export(
        [FromQuery] ReportQuery query,
        [Required(ErrorMessage = "format là bắt buộc (csv hoặc xml).")]
        [EnumDataType(typeof(ReportFormat), ErrorMessage = "format chỉ nhận csv hoặc xml.")]
        ReportFormat? format,
        CancellationToken ct)
    {
        var file = await reports.ExportAsync(query, format.GetValueOrDefault(), ct);
        return File(file.Content, file.ContentType, file.FileName);
    }
}
