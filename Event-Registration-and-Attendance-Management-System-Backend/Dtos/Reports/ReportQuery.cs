using System.ComponentModel.DataAnnotations;

namespace SEvent.Dtos.Reports;

/// <summary>Bộ lọc chung của #53–#56 (report-spec.md mục 2). Ngày theo giờ Việt Nam, lọc theo ngày bắt đầu phiên.</summary>
public class ReportQuery
{
    public DateOnly? From { get; set; }

    public DateOnly? To { get; set; }

    public int? CategoryId { get; set; }

    /// <summary>Organiser bắt buộc gửi, phải là sự kiện của mình.</summary>
    public int? EventId { get; set; }

    public int? SessionId { get; set; }

    /// <summary>Mặc định <c>session</c> nếu có <see cref="EventId"/>, ngược lại <c>category</c>.</summary>
    [EnumDataType(typeof(ReportGroupBy), ErrorMessage = "groupBy chỉ nhận category, event hoặc session.")]
    public ReportGroupBy? GroupBy { get; set; }
}
