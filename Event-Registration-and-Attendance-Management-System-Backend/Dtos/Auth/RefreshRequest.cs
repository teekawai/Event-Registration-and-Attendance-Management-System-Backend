using System.ComponentModel.DataAnnotations;

namespace SEvent.Dtos.Auth;

/// <summary>#3a <c>POST /auth/refresh</c>.</summary>
public sealed class RefreshRequest
{
    [Required(ErrorMessage = "Refresh token là bắt buộc.")]
    [StringLength(4096, ErrorMessage = "Refresh token không hợp lệ.")]
    public string? RefreshToken { get; set; }
}
