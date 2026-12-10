using SEvent.Entities;

namespace SEvent.Services.Auth;

public sealed record IssuedToken(string Token, DateTimeOffset ExpiresAt);

public interface ITokenService
{
    /// <summary>BR-03: access token chứa sub, email, name, role.</summary>
    IssuedToken CreateAccessToken(User user);

    /// <summary>Refresh token chỉ chứa sub, audience riêng nên không dùng làm access token được.</summary>
    IssuedToken CreateRefreshToken(User user);

    /// <summary>Id người dùng nếu refresh token hợp lệ và còn hạn; ngược lại <c>null</c>.</summary>
    Task<int?> ValidateRefreshTokenAsync(string refreshToken);
}
