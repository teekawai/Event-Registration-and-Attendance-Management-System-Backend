using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace SEvent.Tests.Infrastructure;

/// <summary>API InMemory với đồng hồ cố định cho các BR điểm danh phụ thuộc thời gian.</summary>
public sealed class ClockApiFactory : InMemoryApiFactory
{
    public FixedTimeProvider Clock { get; } = new(new DateTimeOffset(2026, 12, 20, 0, 0, 0, TimeSpan.Zero));

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<TimeProvider>();
            services.AddSingleton<TimeProvider>(Clock);
        });
    }
}
