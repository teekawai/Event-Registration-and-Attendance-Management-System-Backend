namespace SEvent.Services.Auth;

/// <summary>Cấu hình section <c>Jwt</c>. <c>Key</c> lấy từ user-secrets / biến môi trường <c>Jwt__Key</c>, không commit.</summary>
public sealed class JwtOptions
{
    public const string Section = "Jwt";

    public string Issuer { get; set; } = "SEvent";

    /// <summary>Audience của access token. Refresh token dùng <c>{Audience}.refresh</c> để không dùng thay access token được.</summary>
    public string Audience { get; set; } = "SEvent";

    /// <summary>Khóa ký HS256, tối thiểu <see cref="MinKeyBytes"/> byte (UTF-8).</summary>
    public string Key { get; set; } = string.Empty;

    public const int MinKeyBytes = 32;

    /// <summary>BR-03: access token 15 phút, refresh token 7 ngày.</summary>
    public int AccessTokenMinutes { get; set; } = 15;

    public int RefreshTokenDays { get; set; } = 7;

    public string RefreshAudience => Audience + ".refresh";
}
