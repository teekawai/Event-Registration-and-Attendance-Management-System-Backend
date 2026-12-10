using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SEvent.Entities;
using SEvent.Models;
using SEvent.Tests.Infrastructure;

namespace SEvent.Tests.Auth;

/// <summary>Tiêu chí chấp nhận kích hoạt tài khoản của FR-PA-01 (A4, BR-08).</summary>
public class ActivationApiTests(InMemoryApiFactory factory) : IClassFixture<InMemoryApiFactory>
{
    private const string Password = "matkhau123";
    private const string Code = "K7QM2XPA";

    [Fact]
    public async Task Register_InactiveAccountWithCorrectCode_ActivatesAndKeepsRoles()
    {
        var email = await AddInactiveAsync(Role.Participant, Role.Staff);

        var response = await Register(email, Code.ToLowerInvariant(), fullName: "An Đã Kích Hoạt", phone: "0912345678");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await ReadJsonAsync(response);
        Assert.False(string.IsNullOrEmpty(body.GetProperty("accessToken").GetString()));
        Assert.Equal(["Staff", "Participant"], body.GetProperty("user").GetProperty("roles").EnumerateArray().Select(r => r.GetString()));

        var user = await factory.FindUserAsync(email);
        Assert.NotNull(user!.PasswordHash);
        Assert.Null(user.ActivationCodeHash);
        Assert.Equal("An Đã Kích Hoạt", user.FullName);
        Assert.Equal("0912345678", user.Phone);
        Assert.Equal(1, await CountStaffAssignmentsAsync(user.Id));

        var login = await factory.CreateClient().PostAsJsonAsync("/api/auth/login", new { email, password = Password });
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("ZZZZZZZZ")]
    public async Task Register_InactiveAccountMissingOrWrongCode_Returns400AndStaysInactive(string? code)
    {
        var email = await AddInactiveAsync(Role.Participant);

        var response = await Register(email, code);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await ReadJsonAsync(response);
        Assert.Equal("VALIDATION_FAILED", body.GetProperty("code").GetString());
        Assert.True(body.GetProperty("errors").TryGetProperty("activationCode", out _));
        var user = await factory.FindUserAsync(email);
        Assert.Null(user!.PasswordHash);
        Assert.NotNull(user.ActivationCodeHash);
    }

    [Fact]
    public async Task Register_CodeReusedAfterActivation_Returns409()
    {
        var email = await AddInactiveAsync(Role.Participant);
        Assert.Equal(HttpStatusCode.Created, (await Register(email, Code)).StatusCode);

        var again = await Register(email, Code);

        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
    }

    [Fact]
    public async Task Register_RoleAdminInBody_StillParticipant()
    {
        var email = $"role.{Guid.NewGuid():N}@activation.vn";

        var response = await factory.CreateClient().PostAsJsonAsync("/api/auth/register",
            new { email, password = Password, fullName = "Người Mới", role = "Admin" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var roles = (await ReadJsonAsync(response)).GetProperty("user").GetProperty("roles").EnumerateArray().Select(r => r.GetString());
        Assert.Equal(["Participant"], roles);
    }

    private Task<HttpResponseMessage> Register(string email, string? code, string fullName = "Người Dùng", string? phone = null) =>
        factory.CreateClient().PostAsJsonAsync("/api/auth/register",
            new { email, password = Password, fullName, phone, activationCode = code });

    /// <summary>Tài khoản chưa kích hoạt có mã <see cref="Code"/> và 1 phân công Staff, như sau khi Organiser gán (FR-OR-04).</summary>
    private async Task<string> AddInactiveAsync(params Role[] roles)
    {
        var email = $"an.{Guid.NewGuid():N}@activation.vn";
        var user = await factory.AddUserAsync(email, null, "Chưa Kích Hoạt", roles);

        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var tracked = await db.Users.SingleAsync(u => u.Id == user.Id);
        tracked.ActivationCodeHash = BCrypt.Net.BCrypt.HashPassword(Code, workFactor: 4);
        var ev = new Event
        {
            Name = "Sự kiện thử",
            Category = new Category { Name = $"Loại {Guid.NewGuid():N}" },
            OrganiserId = user.Id,
            StartAt = DateTimeOffset.UtcNow.AddDays(5),
            EndAt = DateTimeOffset.UtcNow.AddDays(5).AddHours(2),
            RegistrationDeadline = DateTimeOffset.UtcNow.AddDays(4),
        };
        ev.Staff.Add(new EventStaff { UserId = user.Id });
        db.Events.Add(ev);
        await db.SaveChangesAsync();
        return email;
    }

    private async Task<int> CountStaffAssignmentsAsync(int userId)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        return await db.EventStaff.CountAsync(s => s.UserId == userId);
    }

    private static async Task<JsonElement> ReadJsonAsync(HttpResponseMessage response) =>
        JsonElement.Parse(await response.Content.ReadAsStringAsync());
}
