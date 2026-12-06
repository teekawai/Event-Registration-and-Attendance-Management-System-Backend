using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using SEvent.Tests.Infrastructure;

namespace SEvent.Tests;

public class StartupTests(SEventApiFactory factory) : IClassFixture<SEventApiFactory>
{
    [Fact]
    public async Task OpenApi_Development_ExposesBearerSecurityScheme()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/openapi/v1.json");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var bearer = doc.RootElement.GetProperty("components").GetProperty("securitySchemes").GetProperty("Bearer");
        Assert.Equal("bearer", bearer.GetProperty("scheme").GetString());
    }

    [Fact]
    public void Startup_MissingJwtKey_Throws()
    {
        // Môi trường "Testing" không nạp user-secrets, nên chắc chắn không có Jwt:Key.
        using var noKey = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(b => b.UseEnvironment("Testing"));

        var ex = Assert.Throws<InvalidOperationException>(() => noKey.CreateClient());
        Assert.Contains("Jwt:Key", ex.Message, StringComparison.Ordinal);
    }
}
