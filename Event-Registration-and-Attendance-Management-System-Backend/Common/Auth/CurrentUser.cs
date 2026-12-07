using System.Globalization;
using System.Security.Claims;
using SEvent.Common.Errors;
using SEvent.Entities;

namespace SEvent.Common.Auth;

public sealed class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    private ClaimsPrincipal? Principal => accessor.HttpContext?.User;

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true;

    public int Id => int.TryParse(Find(JwtClaimNames.Subject), NumberStyles.None, CultureInfo.InvariantCulture, out var id)
        ? id
        : throw Unauthenticated();

    public Role Role => Enum.TryParse<Role>(Find(JwtClaimNames.Role), ignoreCase: false, out var role)
        ? role
        : throw Unauthenticated();

    public bool IsAdmin => IsAuthenticated && Find(JwtClaimNames.Role) == AppRoles.Admin;

    public void EnsureOwnerOrAdmin(int ownerId)
    {
        if (!IsAdmin && Id != ownerId)
        {
            throw AppException.Forbidden();
        }
    }

    private string? Find(string claim) => IsAuthenticated ? Principal!.FindFirst(claim)?.Value : null;

    private static AppException Unauthenticated() =>
        new(ErrorCodes.Unauthorized, "Bạn cần đăng nhập để tiếp tục.");
}
