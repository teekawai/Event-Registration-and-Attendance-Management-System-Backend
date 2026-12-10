using System.ComponentModel.DataAnnotations;
using SEvent.Entities;

namespace SEvent.Dtos.Staffing;

/// <summary>#28, #31 Gán Staff/Speaker theo email (FR-OR-04, FR-OR-05, BR-07).</summary>
public sealed class AssignPersonRequest
{
    // BR-01
    [Required(ErrorMessage = "Email là bắt buộc.")]
    [StringLength(255, ErrorMessage = "Email tối đa 255 ký tự.")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
    public string? Email { get; set; }

    /// <summary>Bắt buộc khi email chưa có tài khoản; bị bỏ qua nếu tài khoản đã có (BR-07).</summary>
    // BR-06
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Họ tên từ 2 đến 100 ký tự.")]
    public string? FullName { get; set; }

    // BR-06
    [RegularExpression(@"^\+?\d{9,15}$", ErrorMessage = "Số điện thoại gồm 9–15 chữ số, có thể có dấu + ở đầu.")]
    public string? Phone { get; set; }

    [StringLength(200, ErrorMessage = "Đơn vị tối đa 200 ký tự.")]
    public string? Organization { get; set; }
}

/// <summary>#27, #30 Một Staff/Speaker đã gán.</summary>
public sealed record AssignedPersonDto(
    int UserId,
    string Email,
    string FullName,
    string? Phone,
    string? Organization,
    bool IsActivated);

/// <summary>
/// #28, #31 Kết quả gán. <see cref="ActivationCode"/> chỉ khác <c>null</c> khi tài khoản chưa kích hoạt;
/// trả nguyên văn đúng một lần (BR-08).
/// </summary>
public sealed record AssignResultDto(
    int UserId,
    string Email,
    string FullName,
    string? Phone,
    string? Organization,
    bool IsActivated,
    bool AccountCreated,
    string? ActivationCode);

/// <summary>#34 Một phiên Speaker đang đăng nhập được gán (FR-SP-01).</summary>
public sealed record SpeakerSessionDto(
    int SessionId,
    string SessionTitle,
    DateTimeOffset StartAt,
    DateTimeOffset EndAt,
    int EventId,
    string EventName,
    EventStatus EventStatus,
    int VenueId,
    string VenueName,
    int RegistrationCount);
