using System.ComponentModel.DataAnnotations;
using SEvent.Common.Paging;
using SEvent.Dtos.Auth;
using SEvent.Entities;

namespace SEvent.Dtos.Users;

/// <summary>#4 Một dòng của trang Người dùng (FR-AD-01).</summary>
public sealed record UserListItemDto(
    int Id,
    string Email,
    string FullName,
    IReadOnlyList<Role> Roles,
    string? Phone,
    string? Organization,
    bool IsActivated,
    DateTimeOffset CreatedAt);

/// <summary>#6 Organiser gọn cho dropdown gán sự kiện (FR-AD-06).</summary>
public sealed record OrganiserOptionDto(int Id, string FullName, string? Organization);

/// <summary>#4 Tham số của FR-AD-01: phân trang NFR-07 + lọc role.</summary>
public sealed class UserQuery : PagedRequest
{
    /// <summary>Lọc tài khoản <b>có</b> role này (tài khoản nhiều role xuất hiện ở mọi bộ lọc tương ứng).</summary>
    [EnumDataType(typeof(Role), ErrorMessage = "Role không hợp lệ.")]
    public Role? Role { get; set; }
}

/// <summary>#5 Admin tạo tài khoản Organiser (FR-AD-02).</summary>
public sealed class CreateOrganiserRequest
{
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
    [Required(ErrorMessage = "Họ tên là bắt buộc.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Họ tên từ 2 đến 100 ký tự.")]
    public string? FullName { get; set; }

    // BR-06
    [RegularExpression(@"^\+?\d{9,15}$", ErrorMessage = "Số điện thoại gồm 9–15 chữ số, có thể có dấu + ở đầu.")]
    public string? Phone { get; set; }

    [Required(ErrorMessage = "Tên đơn vị là bắt buộc.")]
    [StringLength(200, ErrorMessage = "Tên đơn vị tối đa 200 ký tự.")]
    public string? Organization { get; set; }
}
