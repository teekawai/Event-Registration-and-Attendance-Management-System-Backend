using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SEvent.Tests.Infrastructure;

namespace SEvent.Tests.Venues;

/// <summary>API InMemory với đồng hồ cố định, để test FR-AD-05 2b không phụ thuộc giờ chạy test.</summary>
public sealed class VenuesApiFactory : InMemoryApiFactory
{
    public FixedTimeProvider Clock { get; } = new(new DateTimeOffset(2026, 12, 10, 2, 0, 0, TimeSpan.Zero));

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
