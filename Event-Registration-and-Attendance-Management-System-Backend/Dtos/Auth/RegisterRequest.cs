using System.ComponentModel.DataAnnotations;

namespace SEvent.Dtos.Auth;

/// <summary>FR-PA-01. Không có trường role: tài khoản tự đăng ký luôn là Participant.</summary>
public sealed class RegisterRequest
{
    // BR-06
    [Required(ErrorMessage = "Họ tên là bắt buộc.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Họ tên từ 2 đến 100 ký tự.")]
    public string? FullName { get; set; }

    // BR-01
    [Required(ErrorMessage = "Email là bắt buộc.")]
    [StringLength(255, ErrorMessage = "Email tối đa 255 ký tự.")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
    public string? Email { get; set; }

    // BR-05
    [Required(ErrorMessage = "Mật khẩu là bắt buộc.")]
    [StringLength(64, MinimumLength = 8, ErrorMessage = AuthMessages.PasswordRule)]
    [RegularExpression(@"^(?=.*\p{L})(?=.*\d).+$", ErrorMessage = AuthMessages.PasswordRule)]
    public string? Password { get; set; }

    // BR-06
    [RegularExpression(@"^\+?\d{9,15}$", ErrorMessage = "Số điện thoại gồm 9–15 chữ số, có thể có dấu + ở đầu.")]
    public string? Phone { get; set; }

    /// <summary>BR-08: bắt buộc khi email là tài khoản chưa kích hoạt (A4); bỏ qua với email mới.</summary>
    [StringLength(8, MinimumLength = 8, ErrorMessage = AuthMessages.ActivationCodeInvalid)]
    public string? ActivationCode { get; set; }
}
