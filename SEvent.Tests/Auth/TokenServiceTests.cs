using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using SEvent.Entities;
using SEvent.Services.Auth;
using SEvent.Tests.Infrastructure;

namespace SEvent.Tests.Auth;

/// <summary>BR-03: refresh token 7 ngày, kiểm tra hạn bằng cùng TimeProvider đã tạo token.</summary>
public class TokenServiceTests
{
    private readonly FakeTimeProvider _time = new(new DateTimeOffset(2026, 12, 9, 1, 0, 0, TimeSpan.Zero));

    private TokenService CreateService() => new(
        Options.Create(new JwtOptions { Key = SEventApiFactory.TestJwtKey, RefreshTokenDays = 7 }), _time);

    private static User UserWithId(int id) => new() { Id = id, Email = "an@example.com", FullName = "An", Role = Role.Participant };

    [Fact]
    public async Task ValidateRefreshTokenAsync_BeforeExpiry_ReturnsUserId()
    {
        var service = CreateService();
        var refresh = service.CreateRefreshToken(UserWithId(42));

        _time.Advance(TimeSpan.FromDays(6));

        Assert.Equal(42, await service.ValidateRefreshTokenAsync(refresh.Token));
    }

    [Fact]
    public async Task ValidateRefreshTokenAsync_AfterExpiry_ReturnsNull()
    {
        var service = CreateService();
        var refresh = service.CreateRefreshToken(UserWithId(42));

        _time.Advance(TimeSpan.FromDays(7) + TimeSpan.FromSeconds(1));

        Assert.Null(await service.ValidateRefreshTokenAsync(refresh.Token));
    }

    [Fact]
    public void CreateAccessToken_Default_ExpiresAfter15Minutes()
    {
        var service = new TokenService(Options.Create(new JwtOptions { Key = SEventApiFactory.TestJwtKey }), _time);

        var access = service.CreateAccessToken(UserWithId(1));

        Assert.Equal(_time.GetUtcNow().AddMinutes(15), access.ExpiresAt);
    }
}
