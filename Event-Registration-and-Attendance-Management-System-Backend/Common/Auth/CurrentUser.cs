using System.Globalization;
using System.Security.Claims;
using SEvent.Common.Errors;
using SEvent.Entities;

namespace SEvent.Common.Auth;

public sealed class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    private IReadOnlySet<Role>? _roles;

    private ClaimsPrincipal? Principal => accessor.HttpContext?.User;

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true;

    public int Id => int.TryParse(Find(JwtClaimNames.Subject), NumberStyles.None, CultureInfo.InvariantCulture, out var id)
        ? id
        : throw new AppException(ErrorCodes.Unauthorized, "Bạn cần đăng nhập để tiếp tục.");

    // A1: claim "role" lặp lại cho mỗi role của tài khoản
    public IReadOnlySet<Role> Roles => _roles ??= IsAuthenticated
        ? Principal!.FindAll(JwtClaimNames.Role)
            .Select(c => Enum.TryParse<Role>(c.Value, ignoreCase: false, out var role) ? role : (Role?)null)
            .OfType<Role>()
            .ToHashSet()
        : new HashSet<Role>();

    public bool IsInRole(Role role) => Roles.Contains(role);

    public bool IsAdmin => IsInRole(Role.Admin);

    public void EnsureOwnerOrAdmin(int ownerId)
    {
        if (!IsAdmin && Id != ownerId)
        {
            throw AppException.Forbidden();
        }
    }

    private string? Find(string claim) => IsAuthenticated ? Principal!.FindFirst(claim)?.Value : null;
}
