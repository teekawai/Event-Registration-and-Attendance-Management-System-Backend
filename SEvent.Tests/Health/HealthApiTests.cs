using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using SEvent.Tests.Infrastructure;

namespace SEvent.Tests.Health;

public class HealthApiTests(InMemoryApiFactory factory) : IClassFixture<InMemoryApiFactory>
{
    [Fact]
    public async Task Health_DatabaseReachable_Returns200Healthy()
    {
        var response = await factory.CreateClient().GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Health_DatabaseUnreachable_Returns503Unhealthy()
    {
        // Cổng 1 trên loopback không có SQL Server: kết nối bị từ chối ngay, không chờ timeout
        using var noDb = new WebApplicationFactory<Program>().WithWebHostBuilder(b => b
            .UseEnvironment("Production")
            .UseSetting("Jwt:Key", SEventApiFactory.TestJwtKey)
            .UseSetting("ConnectionStrings:Default", "Server=127.0.0.1,1;Database=sevent;User Id=x;Password=x;Connect Timeout=2;TrustServerCertificate=True"));

        var response = await noDb.CreateClient().GetAsync("/health");

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Equal("Unhealthy", body);
    }
}
