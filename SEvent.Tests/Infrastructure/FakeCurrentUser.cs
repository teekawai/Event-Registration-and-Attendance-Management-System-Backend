using SEvent.Common.Auth;
using SEvent.Common.Errors;
using SEvent.Entities;

namespace SEvent.Tests.Infrastructure;

/// <summary>User hiện tại cho test service, không cần HttpContext. <c>null</c> = khách chưa đăng nhập.</summary>
public sealed class FakeCurrentUser(int? id, params Role[] roles) : ICurrentUser
{
    public static FakeCurrentUser Guest => new(null);

    public bool IsAuthenticated => id is not null;

    public int Id => id ?? throw new AppException(ErrorCodes.Unauthorized, "Bạn cần đăng nhập để tiếp tục.");

    public IReadOnlySet<Role> Roles { get; } = roles.ToHashSet();

    public bool IsInRole(Role role) => Roles.Contains(role);

    public bool IsAdmin => IsInRole(Role.Admin);

    public void EnsureOwnerOrAdmin(int ownerId)
    {
        if (!IsAdmin && Id != ownerId)
        {
            throw AppException.Forbidden();
        }
    }
}
