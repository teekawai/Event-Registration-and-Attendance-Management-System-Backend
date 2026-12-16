using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SEvent.Dtos.Events;
using SEvent.Entities;
using SEvent.Models;
using SEvent.Repositories.Attendance;
using SEvent.Repositories.Events;
using SEvent.Services.Attendance;
using SEvent.Services.Events;
using SEvent.Tests.Infrastructure;

namespace SEvent.Tests.Events;

/// <summary>
/// BR-29: Staff chốt điểm danh và Organiser hoàn tất sự kiện cùng lúc, mỗi lượt chỉ có 1 dòng lịch sử Confirmed → Absent.
/// Khóa <c>UPDLOCK</c> chỉ có trên SQL Server thật; cách chạy như <c>RegistrationConcurrencySqlServerTests</c>
/// (đặt <c>SEVENT_TEST_SQLSERVER</c>, không đặt thì bỏ qua).
/// </summary>
public class EventCompleteConcurrencySqlServerTests
{
    private const string EnvVar = "SEVENT_TEST_SQLSERVER";
    private const int Registrations = 6;
    private static readonly DateTimeOffset Start = new(2026, 12, 10, 1, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Now = Start.AddHours(10);

    [SqlServerFact]
    public async Task ChangeStatusAsync_CompleteWhileStaffFinalizes_WritesOneAbsentHistoryPerRegistration()
    {
        var server = Environment.GetEnvironmentVariable(EnvVar)!;
        var dbName = $"sevent_test_{Guid.NewGuid():N}";
        var connection = new SqlConnectionStringBuilder(server) { InitialCatalog = dbName }.ConnectionString;
        DbContextOptions<AppDbContext> options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(connection)
            .UseSnakeCaseNamingConvention()
            .Options;

        try
        {
            int eventId, sessionId, organiserId, staffId;
            await using (var setup = new AppDbContext(options))
            {
                await setup.Database.EnsureCreatedAsync();
                (eventId, sessionId, organiserId, staffId) = await SeedAsync(setup);
            }

            using var barrier = new Barrier(2);
            var time = new FixedTimeProvider(Now);
            var finalize = Task.Run(async () =>
            {
                await using var db = new AppDbContext(options);
                var service = new AttendanceService(
                    new AttendanceRepository(db), new FakeCurrentUser(staffId, Role.Staff), time);
                barrier.SignalAndWait();
                return await service.FinalizeAsync(sessionId, CancellationToken.None);
            });
            var complete = Task.Run(async () =>
            {
                await using var db = new AppDbContext(options);
                var service = new EventService(new EventRepository(db), new FakeCurrentUser(organiserId, Role.Organiser), time);
                barrier.SignalAndWait();
                return await service.ChangeStatusAsync(
                    eventId, new ChangeEventStatusRequest { ToStatus = EventStatus.Completed }, CancellationToken.None);
            });
            await Task.WhenAll(finalize, complete);

            await using var check = new AppDbContext(options);
            var absentHistory = await check.RegistrationStatusHistory
                .Where(h => h.FromStatus == RegistrationStatus.Confirmed && h.ToStatus == RegistrationStatus.Absent)
                .GroupBy(h => h.RegistrationId)
                .Select(g => g.Count())
                .ToListAsync();
            Assert.Equal(Registrations, absentHistory.Count);
            Assert.All(absentHistory, count => Assert.Equal(1, count));
        }
        finally
        {
            await using var cleanup = new AppDbContext(options);
            await cleanup.Database.EnsureDeletedAsync();
        }
    }

    private static async Task<(int EventId, int SessionId, int OrganiserId, int StaffId)> SeedAsync(AppDbContext db)
    {
        var organiser = NewUser("organiser", Role.Organiser);
        var staff = NewUser("staff", Role.Staff);
        var participants = Enumerable.Range(1, Registrations).Select(i => NewUser($"p{i}", Role.Participant)).ToArray();
        var ev = new Event
        {
            Name = "Workshop AI",
            Category = new Category { Name = "Hội thảo" },
            Organiser = organiser,
            StartAt = Start,
            EndAt = Start.AddHours(8),
            RegistrationDeadline = Start.AddDays(-1),
            Status = EventStatus.RegistrationClosed,
        };
        ev.Staff.Add(new EventStaff { User = staff });
        var venue = new Venue { Name = "Hội trường A", Address = "A", Capacity = 200 };
        var session = new Session { Title = "Phiên sáng", Event = ev, Venue = venue, StartAt = Start, EndAt = Start.AddHours(2), Capacity = 100 };
        for (var i = 0; i < participants.Length; i++)
        {
            session.Registrations.Add(new Registration
            {
                Code = $"CODE000{i}",
                Participant = participants[i],
                Status = RegistrationStatus.Confirmed,
                RegisteredAt = Start.AddDays(-2),
                UpdatedAt = Start.AddDays(-2),
            });
        }

        db.Sessions.Add(session);
        await db.SaveChangesAsync();
        return (ev.Id, session.Id, organiser.Id, staff.Id);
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
