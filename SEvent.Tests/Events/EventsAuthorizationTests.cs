using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using SEvent.Tests.Infrastructure;

namespace SEvent.Tests.Events;

/// <summary>Lớp quyền 1 (BR-04): role bị chặn ở <c>[Authorize]</c> trước khi chạm DB.</summary>
public class EventsAuthorizationTests(SEventApiFactory factory) : IClassFixture<SEventApiFactory>
{
    [Fact]
    public async Task Create_Guest_Returns401()
    {
        var response = await factory.CreateClient().PostAsJsonAsync("/api/events", new { name = "X" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("Organiser")]
    [InlineData("Participant")]
    public async Task Create_NotAdmin_Returns403(string role)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TestTokens.Create(5, role));

        var response = await client.PostAsJsonAsync("/api/events", new { name = "X" });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task ChangeStatus_Participant_Returns403()
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TestTokens.Create(5, "Participant"));

        var response = await client.PostAsJsonAsync("/api/events/1/status", new { toStatus = "Published" });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Delete_Organiser_Returns403()
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TestTokens.Create(5, "Organiser"));

        var response = await client.DeleteAsync("/api/events/1");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task GetStatusHistory_Participant_Returns403()
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TestTokens.Create(5, "Participant"));

        var response = await client.GetAsync("/api/events/1/status-history");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
