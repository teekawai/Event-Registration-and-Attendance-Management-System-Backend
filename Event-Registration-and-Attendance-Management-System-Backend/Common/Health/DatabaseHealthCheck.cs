using Microsoft.Extensions.Diagnostics.HealthChecks;
using SEvent.Models;

namespace SEvent.Common.Health;

/// <summary>
/// <c>GET /health</c> báo <c>Unhealthy</c> khi API không kết nối được DB, để kiểm tra sau deploy (plan.md, #97)
/// và healthcheck của container phát hiện API còn chạy nhưng mất DB.
/// </summary>
public sealed class DatabaseHealthCheck(AppDbContext db) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        // Không trả chi tiết lỗi kết nối ra ngoài (NFR-05); lỗi thật nằm trong log của API
        return await db.Database.CanConnectAsync(cancellationToken)
            ? HealthCheckResult.Healthy()
            : HealthCheckResult.Unhealthy("Không kết nối được cơ sở dữ liệu.");
    }
}
