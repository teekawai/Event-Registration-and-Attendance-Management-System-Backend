using SEvent.Entities;

namespace SEvent.Dtos.Reports;

/// <summary>8 KPI (report-spec.md mục 3). Tỷ lệ 0–1 làm tròn 4 chữ số, điểm TB 2 chữ số; mẫu số 0 → <c>null</c>.</summary>
public sealed record ReportKpisDto(
    int TotalRegistrations,
    decimal? AttendanceRate,
    decimal? CancellationRate,
    decimal? FillRate,
    int Waitlisted,
    decimal? AverageRating,
    int Absent,
    int CertificatesIssued);

/// <summary>
/// Một dòng bảng tổng hợp (report-spec.md mục 4.1): số đếm theo trạng thái, sức chứa và KPI của nhóm.
/// <see cref="CertificatesIssued"/> là <c>null</c> khi nhóm theo phiên.
/// </summary>
public sealed record ReportRowDto(
    int GroupId,
    string GroupName,
    int Confirmed,
    int Waitlisted,
    int Cancelled,
    int Attended,
    int Absent,
    int Capacity,
    int TotalRegistrations,
    decimal? AttendanceRate,
    decimal? CancellationRate,
    decimal? FillRate,
    decimal? AverageRating,
    int? CertificatesIssued);

/// <summary>#53</summary>
public sealed record ReportSummaryDto(ReportKpisDto Kpis, IReadOnlyList<ReportRowDto> Rows);

/// <summary>#54: số lượt đăng ký mới của một ngày (giờ Việt Nam).</summary>
public sealed record ReportTrendPointDto(DateOnly Date, int Count);

/// <summary>#56: file tải về.</summary>
public sealed record ReportFileDto(byte[] Content, string ContentType, string FileName);

/// <summary>#55: một lượt đăng ký tạo nên con số đã bấm.</summary>
public sealed record ReportDetailItemDto(
    int Id,
    string Code,
    RegistrationStatus Status,
    DateTimeOffset RegisteredAt,
    int SessionId,
    string SessionTitle,
    int EventId,
    string EventName,
    string ParticipantName,
    string ParticipantEmail);
