using Microsoft.AspNetCore.HttpOverrides;
using IPNetwork = System.Net.IPNetwork;

namespace SEvent.Middleware;

/// <summary>
/// #182: đọc IP client từ <c>X-Forwarded-For</c> để rate limit login/register tính theo IP thật khi API nằm sau Caddy
/// và FE. Chỉ tin header từ địa chỉ trong mạng private (mạng docker của compose); request đi thẳng từ IP public (ví dụ
/// ai đó mở cổng 8080 để debug) bị bỏ qua header, client không tự giả IP để né rate limit được.
/// Bật bằng <c>ForwardedHeaders:Enabled</c> (compose.prod.yaml).
/// </summary>
public static class TrustedProxyHeaders
{
    public const string EnabledKey = "ForwardedHeaders:Enabled";

    private static readonly IPNetwork[] PrivateNetworks =
    [
        IPNetwork.Parse("10.0.0.0/8"),
        IPNetwork.Parse("172.16.0.0/12"),
        IPNetwork.Parse("192.168.0.0/16"),
        IPNetwork.Parse("127.0.0.0/8"),
        IPNetwork.Parse("::1/128"),
    ];

    public static IServiceCollection AddTrustedProxyHeaders(this IServiceCollection services) =>
        services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
            options.KnownProxies.Clear();
            options.KnownIPNetworks.Clear();
            foreach (var network in PrivateNetworks)
            {
                options.KnownIPNetworks.Add(network);
            }
        });

    public static IApplicationBuilder UseTrustedProxyHeaders(this IApplicationBuilder app, IConfiguration configuration) =>
        configuration.GetValue<bool>(EnabledKey) ? app.UseForwardedHeaders() : app;
}
