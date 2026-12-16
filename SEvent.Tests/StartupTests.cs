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

    [Theory]
    [InlineData("/openapi/v1.json")]
    [InlineData("/swagger/index.html")]
    public async Task OpenApi_Production_IsServed(string path)
    {
        // NFR-03: Swagger phải có trên bản deploy (môi trường Production)
        using var production = new WebApplicationFactory<Program>().WithWebHostBuilder(b => b
            .UseEnvironment("Production")
            .UseSetting("Jwt:Key", SEventApiFactory.TestJwtKey));

        var response = await production.CreateClient().GetAsync(path);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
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

    [Fact]
    public void Startup_JwtKeyShorterThan32Bytes_Throws()
    {
        // #185: khóa ngắn phải lỗi lúc khởi động, không phải lúc đăng nhập
        using var shortKey = new WebApplicationFactory<Program>().WithWebHostBuilder(b => b
            .UseEnvironment("Testing")
            .UseSetting("Jwt:Key", new string('k', 31)));

        var ex = Assert.Throws<InvalidOperationException>(() => shortKey.CreateClient());
        Assert.Contains("Jwt:Key", ex.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("kkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkk")]
    [InlineData("đđđđđđđđđđđđđđđđ")]
    public void Startup_JwtKeyAtLeast32Bytes_Starts(string key)
    {
        // #185: biên 32 byte, và 16 ký tự có dấu (2 byte UTF-8 mỗi ký tự) vẫn đủ: kiểm đếm byte, không đếm ký tự
        using var app = new WebApplicationFactory<Program>().WithWebHostBuilder(b => b
            .UseEnvironment("Testing")
            .UseSetting("Jwt:Key", key));

        using var client = app.CreateClient();

        Assert.NotNull(client);
    }
}
