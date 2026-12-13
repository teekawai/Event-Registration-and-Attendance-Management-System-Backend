using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SEvent.Models;
using SEvent.Repositories.Categories;

namespace SEvent.Tests.Categories;

/// <summary>
/// Provider InMemory chạy được cả query mà SQL Server không dịch được, nên dịch query phải thử với provider SQL Server.
/// Không có SQL Server: query dịch được thì lỗi ở bước kết nối (<see cref="SqlException"/>), không dịch được thì
/// <see cref="InvalidOperationException"/> ngay trước khi kết nối.
/// </summary>
public class CategoryRepositorySqlServerTests
{
    // Cổng 1 trên loopback không có SQL Server: kết nối bị từ chối ngay
    private static AppDbContext CreateContext() => new(new DbContextOptionsBuilder<AppDbContext>()
        .UseSqlServer("Server=127.0.0.1,1;Database=unused;User Id=x;Password=x;Connect Timeout=2;TrustServerCertificate=True")
        .UseSnakeCaseNamingConvention()
        .Options);

    [Fact]
    public async Task ListAsync_SqlServerProvider_TranslatesToSql()
    {
        await using var db = CreateContext();

        var ex = await Record.ExceptionAsync(() => new CategoryRepository(db).ListAsync(CancellationToken.None));

        Assert.IsType<SqlException>(ex);
    }

    [Fact]
    public async Task GetDtoAsync_SqlServerProvider_TranslatesToSql()
    {
        await using var db = CreateContext();

        var ex = await Record.ExceptionAsync(() => new CategoryRepository(db).GetDtoAsync(1, CancellationToken.None));

        Assert.IsType<SqlException>(ex);
    }
}
