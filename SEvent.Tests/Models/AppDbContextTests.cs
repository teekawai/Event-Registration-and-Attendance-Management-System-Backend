using Microsoft.EntityFrameworkCore;
using SEvent.Models;

namespace SEvent.Tests.Models;

public class AppDbContextTests
{
    // Không mở kết nối: chỉ dựng model với provider SQL Server
    private static AppDbContext CreateContext() => new(new DbContextOptionsBuilder<AppDbContext>()
        .UseSqlServer("Server=unused;Database=unused")
        .UseSnakeCaseNamingConvention()
        .Options);

    [Fact]
    public void Model_ComparedToMigrations_HasNoPendingChanges()
    {
        using var db = CreateContext();

        // Quên chạy `dotnet ef migrations add` sau khi sửa entity thì test này đỏ
        Assert.False(db.Database.HasPendingModelChanges());
    }

    [Fact]
    public void Model_AllEntities_MapToSnakeCaseTables()
    {
        using var db = CreateContext();

        var tables = db.Model.GetEntityTypes().Select(e => e.GetTableName() ?? string.Empty).Order().ToArray();

        Assert.Equal(
            ["categories", "certificates", "event_staff", "event_status_history", "events", "feedbacks",
             "registration_status_history", "registrations", "session_speakers", "sessions", "user_roles", "users", "venues"],
            tables);
    }
}
