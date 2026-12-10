using System.ComponentModel.DataAnnotations;

namespace SEvent.Dtos.Auth;

/// <summary>FR-CM-01.</summary>
public sealed class LoginRequest
{
    [Required(ErrorMessage = "Email là bắt buộc.")]
    [StringLength(255, ErrorMessage = "Email tối đa 255 ký tự.")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Mật khẩu là bắt buộc.")]
    [StringLength(64, ErrorMessage = "Mật khẩu tối đa 64 ký tự.")]
    public string? Password { get; set; }
}
