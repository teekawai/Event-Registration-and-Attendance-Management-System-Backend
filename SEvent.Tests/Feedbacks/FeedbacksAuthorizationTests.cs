using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using SEvent.Tests.Infrastructure;

namespace SEvent.Tests.Feedbacks;

/// <summary>Lớp quyền 1 (BR-04): role bị chặn ở <c>[Authorize]</c> trước khi chạm DB.</summary>
public class FeedbacksAuthorizationTests(SEventApiFactory factory) : IClassFixture<SEventApiFactory>
{
    [Theory]
    [InlineData("Organiser")]
    [InlineData("Admin")]
    public async Task Create_NotParticipant_Returns403(string role)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TestTokens.Create(5, role));

        var response = await client.PostAsJsonAsync("/api/registrations/1/feedback", new { rating = 5 });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task ListBySession_Participant_Returns403()
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TestTokens.Create(5, "Participant"));

        var response = await client.GetAsync("/api/sessions/1/feedbacks");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task ListBySession_Guest_Returns401()
    {
        var response = await factory.CreateClient().GetAsync("/api/sessions/1/feedbacks");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
