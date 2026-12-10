using System.Net;
using System.Net.Http.Headers;
using SEvent.Tests.Infrastructure;

namespace SEvent.Tests.Reports;

/// <summary>Lớp quyền 1 (BR-04) và kiểm tra tham số trước khi chạm DB.</summary>
public class ReportsAuthorizationTests(SEventApiFactory factory) : IClassFixture<SEventApiFactory>
{
    [Fact]
    public async Task Summary_Guest_Returns401()
    {
        var response = await factory.CreateClient().GetAsync("/api/reports/summary");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("Participant")]
    [InlineData("Staff")]
    [InlineData("Speaker")]
    public async Task Summary_NotAdminOrOrganiser_Returns403(string role)
    {
        var response = await Client(role).GetAsync("/api/reports/summary");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Theory]
    [InlineData("/api/reports/summary?groupBy=venue")]
    [InlineData("/api/reports/export")]
    [InlineData("/api/reports/export?format=pdf")]
    [InlineData("/api/reports/details?status=Unknown")]
    public async Task Request_InvalidParameter_Returns400(string url)
    {
        var response = await Client("Admin").GetAsync(url);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private HttpClient Client(string role)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TestTokens.Create(1, role));
        return client;
    }
}
