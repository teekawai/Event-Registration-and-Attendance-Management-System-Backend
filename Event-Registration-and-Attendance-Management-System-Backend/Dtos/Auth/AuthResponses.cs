using SEvent.Entities;

namespace SEvent.Dtos.Auth;

/// <summary>Thông tin user gọn trả kèm token (api-contract.md mục 1.2).</summary>
public sealed record AuthUserDto(int Id, string Email, string FullName, IReadOnlyList<Role> Roles);

/// <summary>Response của đăng nhập và đăng ký (api-contract.md mục 1.2).</summary>
public sealed record AuthResponse(
    string AccessToken,
    DateTimeOffset AccessTokenExpiresAt,
    string RefreshToken,
    DateTimeOffset RefreshTokenExpiresAt,
    AuthUserDto User);

/// <summary>Response của refresh: chỉ cấp access token mới, refresh token giữ nguyên hạn cũ (BR-03).</summary>
public sealed record AccessTokenResponse(string AccessToken, DateTimeOffset AccessTokenExpiresAt);

/// <summary>#3 <c>GET /auth/me</c> (FR-CM-05).</summary>
public sealed record MeResponse(int Id, string Email, string FullName, string? Phone, string? Organization, IReadOnlyList<Role> Roles);
