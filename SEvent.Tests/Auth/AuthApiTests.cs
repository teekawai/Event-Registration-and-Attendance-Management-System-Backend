using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using SEvent.Entities;
using SEvent.Tests.Infrastructure;

namespace SEvent.Tests.Auth;

/// <summary>Tiêu chí chấp nhận của FR-CM-01, FR-PA-01, FR-CM-05 và BR-01…03, BR-05.</summary>
public class AuthApiTests(InMemoryApiFactory factory) : IClassFixture<InMemoryApiFactory>
{
    private const string Password = "matkhau123";
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Login_UppercaseEmail_Succeeds()
    {
        await factory.AddUserAsync("an.nguyen@example.com", Password, Role.Organiser);

        var response = await _client.PostAsJsonAsync("/api/auth/login", new { email = "AN.Nguyen@Example.com", password = Password });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await ReadJsonAsync(response);
        Assert.Equal("an.nguyen@example.com", body.GetProperty("user").GetProperty("email").GetString());
        Assert.Equal(["Organiser"], Roles(body.GetProperty("user")));
        Assert.False(string.IsNullOrEmpty(body.GetProperty("refreshToken").GetString()));
    }

    [Fact]
    public async Task Login_UnknownEmailOrWrongPassword_Returns401WithSameMessage()
    {
        await factory.AddUserAsync("binh@example.com", Password);

        var unknown = await _client.PostAsJsonAsync("/api/auth/login", new { email = "khongco@example.com", password = Password });
        var wrongPassword = await _client.PostAsJsonAsync("/api/auth/login", new { email = "binh@example.com", password = "sai-matkhau1" });

        Assert.Equal(HttpStatusCode.Unauthorized, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, wrongPassword.StatusCode);
        var a = await ReadJsonAsync(unknown);
        var b = await ReadJsonAsync(wrongPassword);
        Assert.Equal("INVALID_CREDENTIALS", a.GetProperty("code").GetString());
        Assert.Equal("Email hoặc mật khẩu không đúng.", a.GetProperty("title").GetString());
        Assert.Equal(a.GetProperty("title").GetString(), b.GetProperty("title").GetString());
        Assert.Equal(a.GetProperty("code").GetString(), b.GetProperty("code").GetString());
    }

    [Fact]
    public async Task Login_MissingPassword_Returns400ValidationFailed()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login", new { email = "x@example.com" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await ReadJsonAsync(response);
        Assert.Equal("VALIDATION_FAILED", body.GetProperty("code").GetString());
        Assert.True(body.GetProperty("errors").TryGetProperty("password", out _));
    }

    [Fact]
    public async Task Me_AfterLogin_IdentifiesUserAndRole()
    {
        var user = await factory.AddUserAsync("staff1@example.com", Password, Role.Staff, "Trần Thị Staff");
        var login = await ReadJsonAsync(await _client.PostAsJsonAsync("/api/auth/login", new { email = "staff1@example.com", password = Password }));

        var me = await GetMeAsync(login.GetProperty("accessToken").GetString()!);

        Assert.Equal(HttpStatusCode.OK, me.StatusCode);
        var body = await ReadJsonAsync(me);
        Assert.Equal(user.Id, body.GetProperty("id").GetInt32());
        Assert.Equal(["Staff"], Roles(body));
        Assert.Equal("Trần Thị Staff", body.GetProperty("fullName").GetString());
    }

    [Theory]
    [InlineData(Password)]
    [InlineData("dummy-password-0")]
    public async Task Login_InactiveAccount_Returns401InvalidCredentials(string password)
    {
        await factory.AddUserAsync("chua.kich.hoat@example.com", null, "Chưa Kích Hoạt", Role.Staff);

        var response = await _client.PostAsJsonAsync("/api/auth/login", new { email = "chua.kich.hoat@example.com", password });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("INVALID_CREDENTIALS", (await ReadJsonAsync(response)).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Login_ParticipantAlsoStaff_ReturnsBothRoles()
    {
        await factory.AddUserAsync("binh@example.com", Password, "Lê Bình", Role.Staff, Role.Participant);
        var login = await ReadJsonAsync(await _client.PostAsJsonAsync("/api/auth/login", new { email = "binh@example.com", password = Password }));

        Assert.Equal(["Staff", "Participant"], Roles(login.GetProperty("user")));

        var me = await GetMeAsync(login.GetProperty("accessToken").GetString()!);
        Assert.Equal(HttpStatusCode.OK, me.StatusCode);
        Assert.Equal(["Staff", "Participant"], Roles(await ReadJsonAsync(me)));
    }

    [Fact]
    public async Task Me_NoToken_Returns401()
    {
        var response = await _client.GetAsync("/api/auth/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("UNAUTHORIZED", (await ReadJsonAsync(response)).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Refresh_ValidRefreshToken_ReturnsWorkingAccessToken()
    {
        await factory.AddUserAsync("chi@example.com", Password);
        var login = await ReadJsonAsync(await _client.PostAsJsonAsync("/api/auth/login", new { email = "chi@example.com", password = Password }));

        var refresh = await _client.PostAsJsonAsync("/api/auth/refresh", new { refreshToken = login.GetProperty("refreshToken").GetString() });

        Assert.Equal(HttpStatusCode.OK, refresh.StatusCode);
        var body = await ReadJsonAsync(refresh);
        Assert.False(body.TryGetProperty("refreshToken", out _));
        var me = await GetMeAsync(body.GetProperty("accessToken").GetString()!);
        Assert.Equal(HttpStatusCode.OK, me.StatusCode);
    }

    [Fact]
    public async Task Refresh_AccessTokenInsteadOfRefresh_Returns401()
    {
        await factory.AddUserAsync("dung@example.com", Password);
        var login = await ReadJsonAsync(await _client.PostAsJsonAsync("/api/auth/login", new { email = "dung@example.com", password = Password }));

        var response = await _client.PostAsJsonAsync("/api/auth/refresh", new { refreshToken = login.GetProperty("accessToken").GetString() });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("UNAUTHORIZED", (await ReadJsonAsync(response)).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Refresh_ExpiredRefreshToken_Returns401()
    {
        var expired = TestTokens.Create(1, "Participant", audience: "SEvent.refresh", expires: DateTime.UtcNow.AddMinutes(-1));

        var response = await _client.PostAsJsonAsync("/api/auth/refresh", new { refreshToken = expired });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Me_RefreshTokenAsBearer_Returns401()
    {
        await factory.AddUserAsync("em@example.com", Password);
        var login = await ReadJsonAsync(await _client.PostAsJsonAsync("/api/auth/login", new { email = "em@example.com", password = Password }));

        var me = await GetMeAsync(login.GetProperty("refreshToken").GetString()!);

        Assert.Equal(HttpStatusCode.Unauthorized, me.StatusCode);
    }

    [Fact]
    public async Task Register_WithRoleAdminField_CreatesParticipantAndLogsIn()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/register", new
        {
            fullName = "  Phạm Gia  ",
            email = "Gia.Pham@Example.com",
            password = Password,
            phone = "+84901234567",
            role = "Admin",
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await ReadJsonAsync(response);
        Assert.Equal(["Participant"], Roles(body.GetProperty("user")));

        var saved = await factory.FindUserAsync("gia.pham@example.com");
        Assert.NotNull(saved);
        Assert.Equal([Role.Participant], saved.Roles.Select(r => r.Role));
        Assert.Equal("Phạm Gia", saved.FullName);
        Assert.NotEqual(Password, saved.PasswordHash);
        Assert.True(BCrypt.Net.BCrypt.Verify(Password, saved.PasswordHash));

        var me = await GetMeAsync(body.GetProperty("accessToken").GetString()!);
        Assert.Equal(HttpStatusCode.OK, me.StatusCode);
    }

    [Fact]
    public async Task Register_EmailExistsWithDifferentCase_Returns409()
    {
        await factory.AddUserAsync("hoa@example.com", Password);

        var response = await _client.PostAsJsonAsync("/api/auth/register", new { fullName = "Hoa", email = "HOA@example.com", password = Password });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var body = await ReadJsonAsync(response);
        Assert.Equal("CONFLICT", body.GetProperty("code").GetString());
        Assert.True(body.GetProperty("errors").TryGetProperty("email", out _));
    }

    [Theory]
    [InlineData("ngan1", "password")]
    [InlineData("khongcoso", "password")]
    [InlineData("12345678", "password")]
    [InlineData("matkhau1", "phone", "12ab")]
    [InlineData("matkhau1", "fullName", null, " ")]
    public async Task Register_InvalidField_Returns400ForThatField(string password, string field, string? phone = null, string fullName = "Lê Khánh")
    {
        var response = await _client.PostAsJsonAsync("/api/auth/register", new { fullName, email = $"{Guid.NewGuid():N}@example.com", password, phone });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await ReadJsonAsync(response);
        Assert.Equal("VALIDATION_FAILED", body.GetProperty("code").GetString());
        Assert.True(body.GetProperty("errors").TryGetProperty(field, out _), $"expected error on '{field}'");
    }

    private async Task<HttpResponseMessage> GetMeAsync(string token)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/auth/me");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return await _client.SendAsync(request);
    }

    private static string[] Roles(JsonElement user) =>
        [.. user.GetProperty("roles").EnumerateArray().Select(r => r.GetString()!)];

    private static async Task<JsonElement> ReadJsonAsync(HttpResponseMessage response)
    {
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return doc.RootElement.Clone();
    }
}
