using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace SEvent.Tests.Infrastructure;

/// <summary>
/// Chạy API trong bộ nhớ cho integration test. Môi trường Development để có /openapi,
/// Jwt:Key là giá trị giả chỉ dùng cho test (không phải secret thật).
/// </summary>
public class SEventApiFactory : WebApplicationFactory<Program>
{
    public const string TestJwtKey = "test-only-jwt-signing-key-at-least-32-chars";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting("Jwt:Key", TestJwtKey);
    }
}
