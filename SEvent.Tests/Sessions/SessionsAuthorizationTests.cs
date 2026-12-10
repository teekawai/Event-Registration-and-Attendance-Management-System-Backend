using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using SEvent.Tests.Infrastructure;

namespace SEvent.Tests.Sessions;

/// <summary>Lớp quyền 1 (BR-04): role bị chặn ở <c>[Authorize]</c> trước khi chạm DB.</summary>
public class SessionsAuthorizationTests(SEventApiFactory factory) : IClassFixture<SEventApiFactory>
{
    [Fact]
    public async Task Create_Guest_Returns401()
    {
        var response = await factory.CreateClient().PostAsJsonAsync("/api/events/1/sessions", new { title = "X" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("Participant")]
    [InlineData("Staff")]
    [InlineData("Speaker")]
    public async Task Update_NotAdminOrOrganiser_Returns403(string role)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TestTokens.Create(5, role));

        var response = await client.PutAsJsonAsync("/api/sessions/1", new { title = "X" });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Delete_Participant_Returns403()
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TestTokens.Create(5, "Participant"));

        var response = await client.DeleteAsync("/api/sessions/1");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
