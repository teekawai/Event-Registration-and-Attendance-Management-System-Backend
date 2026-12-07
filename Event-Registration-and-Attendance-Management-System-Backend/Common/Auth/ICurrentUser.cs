using SEvent.Entities;

namespace SEvent.Common.Auth;

/// <summary>Người đang gọi API, đọc từ access token. Dùng trong service để kiểm tra sở hữu (BR-04).</summary>
public interface ICurrentUser
{
    bool IsAuthenticated { get; }

    /// <summary>Id người dùng; ném <c>401</c> nếu chưa đăng nhập.</summary>
    int Id { get; }

    /// <summary>Các role của tài khoản (A1: một tài khoản có thể nhiều role). Rỗng nếu chưa đăng nhập.</summary>
    IReadOnlySet<Role> Roles { get; }

    bool IsInRole(Role role);

    bool IsAdmin { get; }

    /// <summary>BR-04: Admin hoặc đúng chủ sở hữu thì qua, ngược lại ném <c>403 FORBIDDEN</c>.</summary>
    void EnsureOwnerOrAdmin(int ownerId);
}
