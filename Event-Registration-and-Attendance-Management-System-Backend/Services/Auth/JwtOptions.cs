namespace SEvent.Services.Auth;

/// <summary>Cấu hình section <c>Jwt</c>. <c>Key</c> lấy từ user-secrets / biến môi trường <c>Jwt__Key</c>, không commit.</summary>
public sealed class JwtOptions
{
    public const string Section = "Jwt";

    public string Issuer { get; set; } = "SEvent";

    /// <summary>Audience của access token. Refresh token dùng <c>{Audience}.refresh</c> để không dùng thay access token được.</summary>
    public string Audience { get; set; } = "SEvent";

    public string Key { get; set; } = string.Empty;

    /// <summary>BR-03: thời hạn chưa chốt, giá trị đề xuất ở api-contract.md mục 1.2.</summary>
    public int AccessTokenMinutes { get; set; } = 60;

    public int RefreshTokenDays { get; set; } = 7;

    public string RefreshAudience => Audience + ".refresh";
}
