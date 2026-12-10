using System.Net;
using System.Net.Http.Headers;
using SEvent.Tests.Infrastructure;

namespace SEvent.Tests.Registrations;

/// <summary>Lớp quyền 1 (BR-04): role bị chặn ở <c>[Authorize]</c> trước khi chạm DB.</summary>
public class RegistrationsAuthorizationTests(SEventApiFactory factory) : IClassFixture<SEventApiFactory>
{
    private HttpClient ClientAs(string role)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TestTokens.Create(5, role));
        return client;
    }

    [Fact]
    public async Task Register_Organiser_Returns403()
    {
        var response = await ClientAs("Organiser").PostAsync("/api/sessions/1/registrations", null);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Register_Guest_Returns401()
    {
        var response = await factory.CreateClient().PostAsync("/api/sessions/1/registrations", null);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ListBySession_Participant_Returns403()
    {
        var response = await ClientAs("Participant").GetAsync("/api/sessions/1/registrations");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Waitlist_Staff_Returns403()
    {
        var response = await ClientAs("Staff").GetAsync("/api/sessions/1/waitlist");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Get_Speaker_Returns403()
    {
        var response = await ClientAs("Speaker").GetAsync("/api/registrations/1");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
