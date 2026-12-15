using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SEvent.Entities;
using SEvent.Models;
using SEvent.Repositories.Registrations;
using SEvent.Services.Registrations;
using SEvent.Tests.Infrastructure;

namespace SEvent.Tests.Registrations;

/// <summary>
/// BR-22 đăng ký song song: khóa hàng phiên (<c>UPDLOCK</c>) chỉ có trên SQL Server thật, InMemory không kiểm tra được.
/// Đặt <c>SEVENT_TEST_SQLSERVER</c> = chuỗi kết nối tới server (ví dụ
/// <c>Server=(localdb)\MSSQLLocalDB;Integrated Security=true;TrustServerCertificate=True</c>); test tự tạo và xóa DB riêng.
/// Không đặt biến này (CI hiện chưa có SQL Server) thì test bị bỏ qua.
/// </summary>
public class RegistrationConcurrencySqlServerTests
{
    private const string EnvVar = "SEVENT_TEST_SQLSERVER";
    private static readonly DateTimeOffset Now = new(2026, 12, 10, 1, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Start = new(2026, 12, 20, 1, 0, 0, TimeSpan.Zero);

    [SqlServerFact]
    public async Task RegisterAsync_ManyParallelRequestsForLastSeats_ConfirmsExactlyCapacity()
    {
        const int capacity = 2;
        const int participants = 8;
        var server = Environment.GetEnvironmentVariable(EnvVar)!;
        var dbName = $"sevent_test_{Guid.NewGuid():N}";
        var connection = new SqlConnectionStringBuilder(server) { InitialCatalog = dbName }.ConnectionString;
        DbContextOptions<AppDbContext> options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(connection)
            .UseSnakeCaseNamingConvention()
            .Options;

        try
        {
            int sessionId;
            int[] userIds;
            await using (var setup = new AppDbContext(options))
            {
                await setup.Database.EnsureCreatedAsync();
                (sessionId, userIds) = await SeedAsync(setup, capacity, participants);
            }

            using var barrier = new Barrier(participants);
            var results = await Task.WhenAll(userIds.Select(userId => Task.Run(async () =>
            {
                await using var db = new AppDbContext(options);
                var service = new RegistrationService(
                    new RegistrationRepository(db), new FakeCurrentUser(userId, Role.Participant), new FixedTimeProvider(Now));
                barrier.SignalAndWait();
                return await service.RegisterAsync(sessionId, CancellationToken.None);
            })));

            Assert.Equal(capacity, results.Count(r => r.Status == RegistrationStatus.Confirmed));
            var waitlist = results.Where(r => r.Status == RegistrationStatus.Waitlisted).Select(r => r.WaitlistPosition).Order();
            Assert.Equal(Enumerable.Range(1, participants - capacity).Select(p => (int?)p), waitlist);
        }
        finally
        {
            await using var cleanup = new AppDbContext(options);
            await cleanup.Database.EnsureDeletedAsync();
        }
    }

    private static async Task<(int SessionId, int[] UserIds)> SeedAsync(AppDbContext db, int capacity, int participants)
    {
        var organiser = NewUser("organiser", Role.Organiser);
        var users = Enumerable.Range(1, participants).Select(i => NewUser($"p{i}", Role.Participant)).ToArray();
        var venue = new Venue { Name = "Hội trường A", Address = "A", Capacity = 200 };
        var ev = new Event
        {
            Name = "Workshop AI",
            Category = new Category { Name = "Hội thảo" },
            Organiser = organiser,
            StartAt = Start,
            EndAt = Start.AddHours(8),
            RegistrationDeadline = Start.AddDays(-1),
            Status = EventStatus.Published,
        };
        var session = new Session { Title = "Phiên sáng", Event = ev, Venue = venue, StartAt = Start, EndAt = Start.AddHours(2), Capacity = capacity };
        db.AddRange(users);
        db.Sessions.Add(session);
        await db.SaveChangesAsync();
        return (session.Id, users.Select(u => u.Id).ToArray());
    }

    private static User NewUser(string name, Role role)
    {
        var user = new User { Email = $"{name}@example.com", FullName = name, PasswordHash = "x" };
        user.Roles.Add(new UserRole { Role = role });
        return user;
    }

    private sealed class SqlServerFactAttribute : FactAttribute
    {
        public SqlServerFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(EnvVar)))
            {
                Skip = $"Đặt biến môi trường {EnvVar} để chạy test trên SQL Server thật.";
            }
        }
    }
}
