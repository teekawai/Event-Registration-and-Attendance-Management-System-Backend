using System.Net;
using System.Net.Http.Headers;
using SEvent.Tests.Infrastructure;

namespace SEvent.Tests.Certificates;

/// <summary>Lớp quyền 1 (BR-04): role bị chặn ở <c>[Authorize]</c> trước khi chạm DB.</summary>
public class CertificatesAuthorizationTests(SEventApiFactory factory) : IClassFixture<SEventApiFactory>
{
    private HttpClient ClientAs(string role)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TestTokens.Create(5, role));
        return client;
    }

    [Fact]
    public async Task Issue_Participant_Returns403()
    {
        var response = await ClientAs("Participant").PostAsync("/api/events/1/certificates/issue", null);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Eligibility_Staff_Returns403()
    {
        var response = await ClientAs("Staff").GetAsync("/api/events/1/certificates/eligibility");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task ListMine_Organiser_Returns403()
    {
        var response = await ClientAs("Organiser").GetAsync("/api/me/certificates");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Get_Guest_Returns401()
    {
        var response = await factory.CreateClient().GetAsync("/api/certificates/1");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
