namespace SEvent.Entities;

/// <summary>Thứ tự hiển thị role (A1), dùng chung cho token, <c>/auth/me</c> và danh sách người dùng.</summary>
public static class RoleOrdering
{
    /// <summary>
    /// Role không trùng, theo thứ tự khai báo của <see cref="Role"/> (Admin, Organiser, Staff, Speaker, Participant).
    /// Sắp trong bộ nhớ: role lưu dạng chuỗi nên sắp trong SQL sẽ ra thứ tự bảng chữ cái.
    /// </summary>
    public static IReadOnlyList<Role> InDisplayOrder(this IEnumerable<Role> roles) => [.. roles.Distinct().Order()];
}
