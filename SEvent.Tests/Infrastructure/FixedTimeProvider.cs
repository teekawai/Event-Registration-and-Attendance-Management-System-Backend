namespace SEvent.Tests.Infrastructure;

/// <summary>Đồng hồ cố định cho test các BR phụ thuộc thời gian.</summary>
public sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
{
    public DateTimeOffset Now { get; set; } = now;

    public override DateTimeOffset GetUtcNow() => Now;
}
