using Microsoft.Extensions.Diagnostics.HealthChecks;
using SEvent.Models;

namespace SEvent.Common.Health;

/// <summary>
/// <c>GET /health</c> báo <c>Unhealthy</c> khi API không kết nối được DB, để kiểm tra sau deploy (plan.md, #97)
/// phát hiện API còn chạy nhưng mất DB.
/// </summary>
public sealed class DatabaseHealthCheck(AppDbContext db) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        // Writer mặc định chỉ trả "Unhealthy" cho client (NFR-05); mô tả bên dưới chỉ ghi vào log của API (HealthCheckEnd, mức Error)
        return await db.Database.CanConnectAsync(cancellationToken)
            ? HealthCheckResult.Healthy()
            : HealthCheckResult.Unhealthy("Không kết nối được cơ sở dữ liệu.");
    }
}
