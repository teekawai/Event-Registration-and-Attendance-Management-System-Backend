using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using SEvent.Tests.Infrastructure;

namespace SEvent.Tests.Auth;

/// <summary>#182: giới hạn tần suất login/register theo IP.</summary>
public sealed class AuthRateLimitTests : IClassFixture<InMemoryApiFactory>, IDisposable
{
    private const int Limit = 2;
    private const string IpHeader = "X-Test-Remote-Ip";

    private readonly WebApplicationFactory<Program> _factory;

    public AuthRateLimitTests(InMemoryApiFactory factory)
    {
        // TestServer không có IP client: middleware đặt RemoteIpAddress theo header của test
        _factory = factory.WithWebHostBuilder(b => b
            .UseSetting("RateLimiting:AuthPermitLimit", Limit.ToString(System.Globalization.CultureInfo.InvariantCulture))
            .ConfigureServices(s => s.AddSingleton<IStartupFilter>(new RemoteIpStartupFilter())));
    }

    public void Dispose() => _factory.Dispose();

    [Fact]
    public async Task Login_OverLimitFromSameIp_Returns429WithRetryAfter()
    {
        var client = Client("203.0.113.10");
        for (var i = 0; i < Limit; i++)
        {
            Assert.Equal(HttpStatusCode.Unauthorized, (await Login(client)).StatusCode);
        }

        var response = await Login(client);

        Assert.Equal(HttpStatusCode.TooManyRequests, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.NotNull(response.Headers.RetryAfter);
        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal("TOO_MANY_REQUESTS", body.RootElement.GetProperty("code").GetString());
    }

    [Fact]
    public async Task Register_OverLimit_Returns429AndOtherIpNotAffected()
    {
        var limited = Client("203.0.113.20");
        for (var i = 0; i < Limit; i++)
        {
            await limited.PostAsJsonAsync("/api/auth/register", new { });
        }

        var blocked = await limited.PostAsJsonAsync("/api/auth/register", new { });
        var otherIp = await Login(Client("203.0.113.21"));

        Assert.Equal(HttpStatusCode.TooManyRequests, blocked.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, otherIp.StatusCode);
    }

    [Fact]
    public async Task Refresh_ManyRequests_NotLimited()
    {
        var client = Client("203.0.113.30");
        for (var i = 0; i < Limit + 2; i++)
        {
            var response = await client.PostAsJsonAsync("/api/auth/refresh", new { refreshToken = "khong-hop-le" });
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }

    private HttpClient Client(string ip)
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Add(IpHeader, ip);
        return client;
    }

    private static Task<HttpResponseMessage> Login(HttpClient client) =>
        client.PostAsJsonAsync("/api/auth/login", new { email = "khong.co@example.com", password = "matkhau123" });

    private sealed class RemoteIpStartupFilter : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
        {
            app.Use((context, nextMiddleware) =>
            {
                if (context.Request.Headers.TryGetValue(IpHeader, out var ip))
                {
                    context.Connection.RemoteIpAddress = IPAddress.Parse(ip.ToString());
                }

                return nextMiddleware(context);
            });
            next(app);
        };
    }
}
