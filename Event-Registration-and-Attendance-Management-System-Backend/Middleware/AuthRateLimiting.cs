using System.Globalization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace SEvent.Middleware;

/// <summary>
/// Giới hạn tần suất đăng nhập/đăng ký theo IP (#182): mỗi request tốn 1–2 lần BCrypt, không chặn thì một vòng lặp
/// đủ làm đầy CPU và dò mật khẩu không bị cản. Vượt giới hạn → <c>429 TOO_MANY_REQUESTS</c> (ProblemDetails do
/// <c>UseStatusCodePages</c> ghi) kèm header <c>Retry-After</c>.
/// </summary>
public static class AuthRateLimiting
{
    public const string Policy = "auth";

    /// <summary>Số request login/register mỗi IP trong 1 phút, đổi bằng <c>RateLimiting:AuthPermitLimit</c>.</summary>
    public const int DefaultPermitLimit = 20;

    private static readonly TimeSpan Window = TimeSpan.FromMinutes(1);

    public static IServiceCollection AddAuthRateLimiting(this IServiceCollection services, IConfiguration configuration)
    {
        var permitLimit = configuration.GetValue("RateLimiting:AuthPermitLimit", DefaultPermitLimit);

        return services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.OnRejected = (context, _) =>
            {
                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                {
                    context.HttpContext.Response.Headers.RetryAfter =
                        ((int)Math.Ceiling(retryAfter.TotalSeconds)).ToString(CultureInfo.InvariantCulture);
                }

                return ValueTask.CompletedTask;
            };

            // IP lấy từ RemoteIpAddress; sau Caddy cần bật forwarded headers (compose.prod.yaml) để đây là IP client.
            // Không có IP (TestServer) thì không giới hạn.
            options.AddPolicy(Policy, context => context.Connection.RemoteIpAddress is { } ip
                ? RateLimitPartition.GetFixedWindowLimiter(ip.ToString(), _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = permitLimit,
                    Window = Window,
                    QueueLimit = 0,
                })
                : RateLimitPartition.GetNoLimiter(string.Empty));
        });
    }
}
