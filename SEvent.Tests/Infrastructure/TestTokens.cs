using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace SEvent.Tests.Infrastructure;

/// <summary>Tạo access token ký bằng khóa test để gọi endpoint cần đăng nhập.</summary>
public static class TestTokens
{
    public static string Create(int userId, string role, string audience = "SEvent", DateTime? expires = null)
    {
        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = "SEvent",
            Audience = audience,
            Expires = expires ?? DateTime.UtcNow.AddMinutes(10),
            Subject = new ClaimsIdentity([new Claim("sub", userId.ToString(System.Globalization.CultureInfo.InvariantCulture)), new Claim("role", role)]),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SEventApiFactory.TestJwtKey)), SecurityAlgorithms.HmacSha256),
        };
        return new JsonWebTokenHandler().CreateToken(descriptor);
    }
}
