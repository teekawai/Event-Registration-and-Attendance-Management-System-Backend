using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SEvent.Entities;
using SEvent.Models;

namespace SEvent.Tests.Infrastructure;

/// <summary>API thật với DB InMemory riêng cho mỗi factory (không cần SQL Server khi chạy CI).</summary>
public class InMemoryApiFactory : SEventApiFactory
{
    private readonly string _dbName = $"sevent-tests-{Guid.NewGuid()}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<AppDbContext>>();
            // InMemory không có transaction và khóa hàng; bỏ cảnh báo để gọi được endpoint mở transaction (BR-22, BR-35).
            // Hệ quả: test dùng factory này chỉ kiểm tra BR-22 tuần tự; đăng ký song song nằm ở RegistrationConcurrencySqlServerTests.
            services.AddDbContext<AppDbContext>(o => o.UseInMemoryDatabase(_dbName)
                .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning)));
        });
    }

    /// <summary>Thêm user trực tiếp vào DB, mật khẩu hash bằng BCrypt như thật.</summary>
    public Task<User> AddUserAsync(string email, string password, Role role = Role.Participant, string fullName = "Người Dùng") =>
        AddUserAsync(email, password, fullName, role);

    /// <summary>Thêm user có 1 hoặc nhiều role (A1); <paramref name="password"/> <c>null</c> = chưa kích hoạt (A4).</summary>
    public async Task<User> AddUserAsync(string email, string? password, string fullName, params Role[] roles)
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var user = new User
        {
            Email = email,
            PasswordHash = password is null ? null : BCrypt.Net.BCrypt.HashPassword(password, workFactor: 4),
            FullName = fullName,
            CreatedAt = DateTimeOffset.UtcNow,
        };
        foreach (var role in roles)
        {
            user.Roles.Add(new UserRole { Role = role });
        }

        db.Users.Add(user);
        await db.SaveChangesAsync();
        return user;
    }

    public async Task<User?> FindUserAsync(string email)
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        return await db.Users.AsNoTracking().Include(u => u.Roles).FirstOrDefaultAsync(u => u.Email == email);
    }
}
