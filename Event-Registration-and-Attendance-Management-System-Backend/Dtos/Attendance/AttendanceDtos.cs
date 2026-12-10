using System.ComponentModel.DataAnnotations;
using SEvent.Entities;

namespace SEvent.Dtos.Attendance;

/// <summary>#41 Check-in bằng mã đăng ký hoặc email (FR-ST-03).</summary>
public sealed class CheckInRequest
{
    [Required(ErrorMessage = "Nhập mã đăng ký hoặc email.")]
    [StringLength(255, ErrorMessage = "Mã hoặc email tối đa 255 ký tự.")]
    public string? Keyword { get; set; }

    /// <summary>BR-30: bắt buộc khi sửa nhầm vắng (<c>Absent → Attended</c>).</summary>
    [StringLength(500, ErrorMessage = "Ghi chú tối đa 500 ký tự.")]
    public string? Note { get; set; }
}

/// <summary>
/// #41 Kết quả check-in. <see cref="AlreadyCheckedIn"/> = <c>true</c> khi lượt đã <c>Attended</c> từ trước:
/// <see cref="CheckInAt"/> là thời điểm cũ, không ghi lịch sử mới (FR-ST-03 3c).
/// </summary>
public sealed record CheckInResultDto(
    int RegistrationId,
    string Code,
    string ParticipantName,
    string ParticipantEmail,
    RegistrationStatus Status,
    DateTimeOffset? CheckInAt,
    bool AlreadyCheckedIn);

/// <summary>#42 Kết quả chốt điểm danh (FR-ST-04).</summary>
public sealed record FinalizeResultDto(int MarkedAbsent);

/// <summary>#43 Số liệu điểm danh của phiên (FR-ST-05). <see cref="AttendanceRate"/> 0–1, làm tròn 4 chữ số.</summary>
public sealed record AttendanceSummaryDto(
    int SessionId,
    int Capacity,
    int Confirmed,
    int Attended,
    int Absent,
    int Waitlisted,
    int Cancelled,
    decimal? AttendanceRate);

/// <summary>#33 Một phiên của sự kiện Staff đang đăng nhập được gán (FR-ST-01).</summary>
public sealed record StaffSessionDto(
    int SessionId,
    string SessionTitle,
    DateTimeOffset StartAt,
    DateTimeOffset EndAt,
    int EventId,
    string EventName,
    EventStatus EventStatus,
    int VenueId,
    string VenueName,
    int Capacity,
    int Confirmed,
    int Attended,
    int Absent);

/// <summary>Số đếm theo trạng thái của 1 phiên, đọc từ DB.</summary>
public sealed record SessionCounts(int Capacity, int Confirmed, int Attended, int Absent, int Waitlisted, int Cancelled);

/// <summary>Thông tin phiên cần cho kiểm tra quyền và cửa sổ điểm danh.</summary>
public sealed record AttendanceSessionInfo(
    int SessionId, int EventId, int OrganiserId, EventStatus EventStatus, DateTimeOffset StartAt, DateTimeOffset EndAt);
