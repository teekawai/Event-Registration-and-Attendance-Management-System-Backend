using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using SEvent.Common.Auth;
using SEvent.Common.Errors;
using SEvent.Entities;

namespace SEvent.Tests.Common;

public class CurrentUserTests
{
    private static CurrentUser Create(int? id, string? role)
    {
        var claims = new List<Claim>();
        if (id is not null)
        {
            claims.Add(new Claim("sub", id.Value.ToString(System.Globalization.CultureInfo.InvariantCulture)));
        }

        if (role is not null)
        {
            claims.Add(new Claim("role", role));
        }

        var identity = claims.Count == 0 ? new ClaimsIdentity() : new ClaimsIdentity(claims, "Bearer");
        var context = new DefaultHttpContext { User = new ClaimsPrincipal(identity) };
        return new CurrentUser(new HttpContextAccessor { HttpContext = context });
    }

    [Fact]
    public void Id_AuthenticatedOrganiser_ReadsSubjectAndRole()
    {
        var user = Create(7, "Organiser");

        Assert.True(user.IsAuthenticated);
        Assert.Equal(7, user.Id);
        Assert.Equal(Role.Organiser, user.Role);
        Assert.False(user.IsAdmin);
    }

    [Fact]
    public void Id_Anonymous_ThrowsUnauthorized()
    {
        var user = Create(null, null);

        var ex = Assert.Throws<AppException>(() => user.Id);

        Assert.Equal(ErrorCodes.Unauthorized, ex.Code);
        Assert.False(user.IsAuthenticated);
    }

    [Fact]
    public void EnsureOwnerOrAdmin_OtherOrganiser_ThrowsForbidden()
    {
        var ex = Assert.Throws<AppException>(() => Create(7, "Organiser").EnsureOwnerOrAdmin(8));

        Assert.Equal(403, ex.Status);
    }

    [Fact]
    public void EnsureOwnerOrAdmin_OwnerOrAdmin_DoesNotThrow()
    {
        Create(7, "Organiser").EnsureOwnerOrAdmin(7);
        Create(1, "Admin").EnsureOwnerOrAdmin(8);
    }

    [Theory]
    [InlineData(ErrorCodes.InvalidState, 422)]
    [InlineData(ErrorCodes.InvalidCredentials, 401)]
    [InlineData("UNKNOWN_CODE", 500)]
    public void StatusOf_Code_MapsToHttpStatus(string code, int expected)
    {
        Assert.Equal(expected, ErrorCodes.StatusOf(code));
    }
}
