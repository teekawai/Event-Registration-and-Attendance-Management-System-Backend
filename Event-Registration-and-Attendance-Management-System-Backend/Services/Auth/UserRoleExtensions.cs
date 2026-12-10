using SEvent.Entities;

namespace SEvent.Services.Auth;

internal static class UserRoleExtensions
{
    /// <summary>Role của user theo <see cref="RoleOrdering"/>, để response và token ổn định (A1).</summary>
    public static IReadOnlyList<Role> SortedRoles(this User user) => user.Roles.Select(r => r.Role).InDisplayOrder();
}
