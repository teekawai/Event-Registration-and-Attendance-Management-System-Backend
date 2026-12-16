using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using SEvent.Entities;
using SEvent.Models;
using SEvent.Models.Seed;
using SEvent.Tests.Infrastructure;

namespace SEvent.Tests.Seed;

/// <summary>NFR-08 và các ràng buộc nghiệp vụ trên dữ liệu seed.</summary>
public sealed class DemoSeederTests : IDisposable
{
    private static readonly DateTimeOffset Now = new(2026, 12, 8, 3, 0, 0, TimeSpan.Zero);

    private readonly AppDbContext _db = new(new DbContextOptionsBuilder<AppDbContext>()
        .UseInMemoryDatabase(Guid.NewGuid().ToString())
        .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
        .Options);

    public void Dispose() => _db.Dispose();

    private DemoSeeder Seeder(string? password = "Demo12345") => new(
        _db,
        new FixedTimeProvider(Now),
        new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { [DemoSeeder.PasswordKey] = password }).Build(),
        NullLogger<DemoSeeder>.Instance);

    [Fact]
    public async Task SeedAsync_EmptyDb_MeetsNfr08()
    {
        Assert.True(await Seeder().SeedAsync(CancellationToken.None));

        Assert.Equal(Enum.GetValues<Role>().ToHashSet(), (await _db.UserRoles.Select(r => r.Role).Distinct().ToListAsync()).ToHashSet());
        var events = await _db.Events.ToListAsync();
        Assert.True(events.Count >= 8);
        Assert.True(events.Select(e => e.CategoryId).Distinct().Count() >= 3);
        Assert.True((events.Max(e => e.StartAt) - events.Min(e => e.StartAt)).TotalDays >= 90);
        Assert.Equal(Enum.GetValues<EventStatus>().ToHashSet(), events.Select(e => e.Status).ToHashSet());
        Assert.True(await _db.Sessions.CountAsync() >= 25);
        Assert.True(await _db.Registrations.CountAsync() >= 300);
        Assert.Equal(
            Enum.GetValues<RegistrationStatus>().ToHashSet(),
            (await _db.Registrations.Select(r => r.Status).Distinct().ToListAsync()).ToHashSet());
        Assert.True(await _db.Feedbacks.AnyAsync());
        Assert.True(await _db.Certificates.AnyAsync());
    }

    [Fact]
    public async Task SeedAsync_EmptyDb_DataFollowsBusinessRules()
    {
        await Seeder().SeedAsync(CancellationToken.None);

        var sessions = await _db.Sessions.Include(s => s.Event).Include(s => s.Venue).Include(s => s.Registrations).ToListAsync();
        foreach (var session in sessions)
        {
            // BR-18, BR-19, BR-22 mục 5
            Assert.True(session.Event.StartAt <= session.StartAt && session.EndAt <= session.Event.EndAt);
            Assert.True(session.Capacity <= session.Venue.Capacity);
            Assert.True(session.Registrations.Count(r => r.Status is RegistrationStatus.Confirmed or RegistrationStatus.Attended) <= session.Capacity);
        }

        var registrations = await _db.Registrations.Include(r => r.StatusHistory).Include(r => r.Session).ToListAsync();
        foreach (var registration in registrations)
        {
            // BR-27: lịch sử bắt đầu từ null và kết thúc ở trạng thái hiện tại
            var history = registration.StatusHistory.OrderBy(h => h.ChangedAt).ThenBy(h => h.Id).ToList();
            Assert.Null(history[0].FromStatus);
            Assert.Equal(registration.Status, history[^1].ToStatus);
            Assert.True(registration.RegisteredAt < Now);
            Assert.Equal(registration.Status == RegistrationStatus.Attended, registration.CheckInAt is not null);
        }

        // BR-22 mục 3: mỗi người tối đa 1 lượt còn hiệu lực ở 1 phiên
        Assert.DoesNotContain(
            registrations.Where(r => r.Status != RegistrationStatus.Cancelled).GroupBy(r => (r.SessionId, r.ParticipantId)),
            g => g.Count() > 1);

        // BR-31: chỉ lượt Attended có đánh giá; BR-34: chỉ người có mặt có chứng nhận
        Assert.All(await _db.Feedbacks.Include(f => f.Registration).ToListAsync(), f => Assert.Equal(RegistrationStatus.Attended, f.Registration.Status));
        foreach (var certificate in await _db.Certificates.ToListAsync())
        {
            Assert.Contains(registrations, r => r.ParticipantId == certificate.ParticipantId
                && r.Session.EventId == certificate.EventId && r.Status == RegistrationStatus.Attended);
        }
    }

    [Fact]
    public async Task SeedAsync_EmptyDb_AccountsHaveFullIdentity()
    {
        await Seeder().SeedAsync(CancellationToken.None);

        var users = await _db.Users.Include(u => u.Roles).ToListAsync();
        foreach (var role in new[] { Role.Organiser, Role.Staff, Role.Speaker })
        {
            Assert.True(users.Count(u => u.Roles.Any(r => r.Role == role)) >= 5);
        }

        // Tài khoản kịch bản demo và Postman vẫn còn
        string[] logins = ["admin@example.com", "organiser1@example.com", "organiser2@example.com", "staff1@example.com", "staff2@example.com",
            "speaker1@example.com", "participant71@example.com", "participant73@example.com"];
        Assert.All(logins, email => Assert.Contains(users, u => u.Email == email));

        // BR-01: email chữ thường, duy nhất; BR-06: số di động 10 chữ số, không trùng
        Assert.All(users, u => Assert.Equal(u.Email.ToLowerInvariant(), u.Email));
        Assert.Equal(users.Count, users.Select(u => u.Email).Distinct().Count());
        Assert.All(users, u => Assert.Matches(@"^0[35789]\d{8}$", u.Phone));
        Assert.Equal(users.Count, users.Select(u => u.Phone).Distinct().Count());
        Assert.All(users, u => Assert.DoesNotMatch(@"\b(Văn|Thị) [A-Z]$", u.FullName));
    }

    [Fact]
    public async Task SeedAsync_EmptyDb_EventsHaveDescriptionAndSingleVenue()
    {
        await Seeder().SeedAsync(CancellationToken.None);

        var events = await _db.Events.Include(e => e.Sessions).ToListAsync();
        Assert.True(events.Count >= 20);
        Assert.All(events, e => Assert.True(e.Description?.Length > 100));
        Assert.All(events, e => Assert.Single(e.Sessions.Select(s => s.VenueId).Distinct()));

        // Kịch bản demo và file XML mẫu dùng sự kiện 9 (phiên 25–27) của organiser1
        var web = events.Single(e => e.Name == "Khóa học Lập trình Web");
        Assert.Equal(9, web.Id);
        Assert.Equal("organiser1@example.com", (await _db.Users.FindAsync(web.OrganiserId))!.Email);
    }

    [Fact]
    public async Task SeedAsync_DbHasData_DoesNothing()
    {
        await Seeder().SeedAsync(CancellationToken.None);
        var count = await _db.Registrations.CountAsync();

        Assert.False(await Seeder().SeedAsync(CancellationToken.None));
        Assert.Equal(count, await _db.Registrations.CountAsync());
    }

    [Theory]
    [InlineData("12345678")]
    [InlineData("abcdefgh")]
    [InlineData("Abc1234")]
    public async Task SeedAsync_PasswordViolatesBr05_Throws(string password)
    {
        await Assert.ThrowsAsync<InvalidOperationException>(() => Seeder(password).SeedAsync(CancellationToken.None));
        Assert.False(await _db.Users.AnyAsync());
    }

    [Fact]
    public async Task SeedAsync_MissingPassword_Throws()
    {
        await Assert.ThrowsAsync<InvalidOperationException>(() => Seeder(password: null).SeedAsync(CancellationToken.None));
        Assert.False(await _db.Users.AnyAsync());
    }
}
