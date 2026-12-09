using System.Globalization;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using SEvent.Common.Auth;
using SEvent.Entities;

namespace SEvent.Services.Auth;

/// <summary>JWT stateless (BR-03): server không lưu phiên, refresh token không thu hồi được trước khi hết hạn.</summary>
public sealed class TokenService(IOptions<JwtOptions> options, TimeProvider time) : ITokenService
{
    private readonly JwtOptions _options = options.Value;
    private readonly JsonWebTokenHandler _handler = new();

    private SymmetricSecurityKey SigningKey => new(Encoding.UTF8.GetBytes(_options.Key));

    public IssuedToken CreateAccessToken(User user)
    {
        ArgumentNullException.ThrowIfNull(user);
        var claims = new Dictionary<string, object>
        {
            [JwtClaimNames.Subject] = user.Id.ToString(CultureInfo.InvariantCulture),
            [JwtClaimNames.Email] = user.Email,
            [JwtClaimNames.Name] = user.FullName,
        };
        // api-contract.md 1.2: claim role là chuỗi khi có 1 role, là mảng khi có nhiều role (A1)
        var roles = user.SortedRoles().Select(r => r.ToString()).ToArray();
        claims[JwtClaimNames.Role] = roles.Length == 1 ? roles[0] : roles;
        return Create(claims, _options.Audience, TimeSpan.FromMinutes(_options.AccessTokenMinutes));
    }

    public IssuedToken CreateRefreshToken(User user)
    {
        ArgumentNullException.ThrowIfNull(user);
        var claims = new Dictionary<string, object>
        {
            [JwtClaimNames.Subject] = user.Id.ToString(CultureInfo.InvariantCulture),
        };
        return Create(claims, _options.RefreshAudience, TimeSpan.FromDays(_options.RefreshTokenDays));
    }

    public async Task<int?> ValidateRefreshTokenAsync(string refreshToken)
    {
        var result = await _handler.ValidateTokenAsync(refreshToken, new TokenValidationParameters
        {
            ValidIssuer = _options.Issuer,
            ValidAudience = _options.RefreshAudience,
            IssuerSigningKey = SigningKey,
            ValidateLifetime = true,
            // Kiểm tra hạn bằng cùng đồng hồ đã dùng để tạo token (TimeProvider), không dùng đồng hồ hệ thống
            LifetimeValidator = (notBefore, expires, _, _) =>
            {
                var now = time.GetUtcNow().UtcDateTime;
                return (notBefore is null || notBefore <= now) && expires is not null && now < expires;
            },
        });

        return result.IsValid
            && result.Claims.TryGetValue(JwtClaimNames.Subject, out var sub)
            && int.TryParse(sub?.ToString(), NumberStyles.None, CultureInfo.InvariantCulture, out var id)
            ? id
            : null;
    }

    private IssuedToken Create(Dictionary<string, object> claims, string audience, TimeSpan lifetime)
    {
        var now = time.GetUtcNow();
        var expires = now.Add(lifetime);
        var token = _handler.CreateToken(new SecurityTokenDescriptor
        {
            Issuer = _options.Issuer,
            Audience = audience,
            Claims = claims,
            IssuedAt = now.UtcDateTime,
            NotBefore = now.UtcDateTime,
            Expires = expires.UtcDateTime,
            SigningCredentials = new SigningCredentials(SigningKey, SecurityAlgorithms.HmacSha256),
        });
        return new IssuedToken(token, expires);
    }
}
