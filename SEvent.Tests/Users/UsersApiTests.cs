using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using SEvent.Entities;
using SEvent.Tests.Infrastructure;

namespace SEvent.Tests.Users;

/// <summary>Tiêu chí chấp nhận của FR-AD-01, FR-AD-02 và endpoint #6; BR-01, BR-05, BR-06.</summary>
public class UsersApiTests(InMemoryApiFactory factory) : IClassFixture<InMemoryApiFactory>
{
    private const string Password = "matkhau123";

    [Fact]
    public async Task List_ManyUsers_ReturnsTenPerPageWithTotal()
    {
        // FR-AD-01: 10 dòng/trang mặc định; dùng q riêng để không lẫn dữ liệu của test khác
        for (var i = 0; i < 23; i++)
        {
            await factory.AddUserAsync($"trang{i}@paging.vn", Password, $"Người {i}", Role.Participant);
        }

        var body = await GetJsonAsync(Admin(), "/api/users?q=paging.vn");

        Assert.Equal(10, body.GetProperty("items").GetArrayLength());
        Assert.Equal(23, body.GetProperty("totalCount").GetInt32());
        Assert.Equal(3, body.GetProperty("totalPages").GetInt32());
    }

    [Fact]
    public async Task List_FilterStaffAndKeyword_ReturnsOnlyMatchingStaff()
    {
        await factory.AddUserAsync("hung.staff@loc.vn", Password, "Trần Hùng", Role.Participant, Role.Staff);
        await factory.AddUserAsync("hung.thamdu@loc.vn", Password, "Lê Hùng", Role.Participant);
        await factory.AddUserAsync("lan.staff@loc.vn", Password, "Phạm Lan", Role.Participant, Role.Staff);

        var body = await GetJsonAsync(Admin(), "/api/users?role=Staff&q=hung");

        var item = Assert.Single(body.GetProperty("items").EnumerateArray());
        Assert.Equal("hung.staff@loc.vn", item.GetProperty("email").GetString());
        // A1: tài khoản nhiều role trả đủ role, theo thứ tự enum
        Assert.Equal(["Staff", "Participant"], item.GetProperty("roles").EnumerateArray().Select(r => r.GetString()));
        Assert.True(item.GetProperty("isActivated").GetBoolean());
    }

    [Fact]
    public async Task List_DefaultSort_NewestFirst()
    {
        await factory.AddUserAsync("cu@sort.vn", Password, "Cũ", Role.Participant);
        await factory.AddUserAsync("moi@sort.vn", Password, "Mới", Role.Participant);

        var body = await GetJsonAsync(Admin(), "/api/users?q=sort.vn");

        var emails = body.GetProperty("items").EnumerateArray().Select(i => i.GetProperty("email").GetString()).ToList();
        Assert.Equal(["moi@sort.vn", "cu@sort.vn"], emails);
    }

    [Fact]
    public async Task List_InactiveAccount_IsActivatedFalse()
    {
        await factory.AddUserAsync("chuakichhoat@a4.vn", null, "Chưa Kích Hoạt", Role.Participant);

        var body = await GetJsonAsync(Admin(), "/api/users?q=a4.vn");

        Assert.False(Assert.Single(body.GetProperty("items").EnumerateArray()).GetProperty("isActivated").GetBoolean());
    }

    [Fact]
    public async Task List_UnsupportedSort_Returns400()
    {
        var response = await Admin().GetAsync("/api/users?sort=password");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.True((await ReadJsonAsync(response)).GetProperty("errors").TryGetProperty("sort", out _));
    }

    [Theory]
    [InlineData("Organiser")]
    [InlineData("Participant")]
    [InlineData("Staff")]
    public async Task Endpoints_NotAdmin_Return403(string role)
    {
        var client = Client(role);

        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync("/api/users")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync("/api/users/organisers/options")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.PostAsJsonAsync("/api/users/organisers", ValidOrganiser("x@x.vn"))).StatusCode);
    }

    [Fact]
    public async Task List_Anonymous_Returns401()
    {
        Assert.Equal(HttpStatusCode.Unauthorized, (await factory.CreateClient().GetAsync("/api/users")).StatusCode);
    }

    [Fact]
    public async Task CreateOrganiser_Valid_Returns201AndCanLogin()
    {
        var response = await Admin().PostAsJsonAsync("/api/users/organisers", ValidOrganiser("Events@New-Org.vn"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await ReadJsonAsync(response);
        Assert.Equal("events@new-org.vn", body.GetProperty("email").GetString());
        Assert.Equal(["Organiser"], body.GetProperty("roles").EnumerateArray().Select(r => r.GetString()));
        Assert.Equal("CLB Sự kiện", body.GetProperty("organization").GetString());
        Assert.True(body.GetProperty("isActivated").GetBoolean());

        // FR-AD-02: Organiser vừa tạo đăng nhập được với role Organiser
        var login = await factory.CreateClient().PostAsJsonAsync("/api/auth/login", new { email = "events@new-org.vn", password = Password });
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        var user = (await ReadJsonAsync(login)).GetProperty("user");
        Assert.Equal(["Organiser"], user.GetProperty("roles").EnumerateArray().Select(r => r.GetString()));
    }

    [Fact]
    public async Task CreateOrganiser_EmailExistsDifferentCase_Returns409()
    {
        // FR-AD-02 4a, BR-01
        await factory.AddUserAsync("events@acme.vn", Password, Role.Participant);

        var response = await Admin().PostAsJsonAsync("/api/users/organisers", ValidOrganiser("Events@Acme.vn"));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.True((await ReadJsonAsync(response)).GetProperty("errors").TryGetProperty("email", out _));
    }

    [Fact]
    public async Task CreateOrganiser_PasswordWithoutDigit_Returns400OnPassword()
    {
        // FR-AD-02 3a, BR-05
        var response = await Admin().PostAsJsonAsync("/api/users/organisers",
            new { email = "nodigit@org.vn", password = "abcdefgh", fullName = "Người Đại Diện", organization = "CLB" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.True((await ReadJsonAsync(response)).GetProperty("errors").TryGetProperty("password", out _));
    }

    [Fact]
    public async Task CreateOrganiser_MissingOrganization_Returns400()
    {
        var response = await Admin().PostAsJsonAsync("/api/users/organisers",
            new { email = "noorg@org.vn", password = Password, fullName = "Người Đại Diện", organization = "   " });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.True((await ReadJsonAsync(response)).GetProperty("errors").TryGetProperty("organization", out _));
    }

    [Fact]
    public async Task OrganiserOptions_ReturnsOnlyOrganisersSortedByName()
    {
        var b = await factory.AddUserAsync("b.org@opt.vn", Password, "Zzz Bình", Role.Organiser);
        var a = await factory.AddUserAsync("a.org@opt.vn", Password, "Zzy An", Role.Organiser);
        var p = await factory.AddUserAsync("p@opt.vn", Password, "Zzz Người tham dự", Role.Participant);

        var response = await Admin().GetAsync("/api/users/organisers/options");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var ids = (await ReadJsonAsync(response)).EnumerateArray().Select(o => o.GetProperty("id").GetInt32()).ToList();
        Assert.DoesNotContain(p.Id, ids);
        Assert.True(ids.IndexOf(a.Id) >= 0 && ids.IndexOf(a.Id) < ids.IndexOf(b.Id));
    }

    private static object ValidOrganiser(string email) => new
    {
        email,
        password = Password,
        fullName = "Nguyễn Đại Diện",
        phone = "+84901234567",
        organization = "CLB Sự kiện",
    };

    private HttpClient Admin() => Client("Admin");

    private HttpClient Client(string role)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TestTokens.Create(1, role));
        return client;
    }

    private static async Task<JsonElement> GetJsonAsync(HttpClient client, string url)
    {
        var response = await client.GetAsync(url);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await ReadJsonAsync(response);
    }

    private static async Task<JsonElement> ReadJsonAsync(HttpResponseMessage response) =>
        JsonElement.Parse(await response.Content.ReadAsStringAsync());
}
