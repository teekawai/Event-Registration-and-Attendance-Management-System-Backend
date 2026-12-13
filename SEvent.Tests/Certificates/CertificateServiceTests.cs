using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using SEvent.Common.Errors;
using SEvent.Dtos.Certificates;
using SEvent.Entities;
using SEvent.Models;
using SEvent.Repositories.Certificates;
using SEvent.Services.Certificates;
using SEvent.Tests.Infrastructure;

namespace SEvent.Tests.Certificates;

/// <summary>Tiêu chí chấp nhận của FR-OR-10, FR-OR-11, FR-PA-08 và BR-34…BR-36.</summary>
public sealed class CertificateServiceTests : IDisposable
{
    private const int AdminId = 1;
    private const int OrganiserId = 2;
    private const int OtherOrganiserId = 3;

    private static readonly DateTimeOffset Now = new(2026, 12, 21, 0, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Start = new(2026, 12, 20, 1, 0, 0, TimeSpan.Zero);

    private readonly AppDbContext _db;
    private readonly FixedTimeProvider _time = new(Now);
    private readonly Event _event;
    private readonly Session _session1;
    private readonly Session _session2;
    private int _nextParticipantId = 100;

    public CertificateServiceTests()
    {
        _db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options);
        _db.Users.AddRange(NewUser(AdminId, Role.Admin), NewUser(OrganiserId, Role.Organiser), NewUser(OtherOrganiserId, Role.Organiser));
        _db.Users.Find(OrganiserId)!.Organization = "CLB Công nghệ";
        var venue = new Venue { Name = "Hội trường A", Address = "A", Capacity = 200 };
        _event = new Event
        {
            Name = "Workshop AI",
            Category = new Category { Name = "Hội thảo" },
            OrganiserId = OrganiserId,
            StartAt = Start,
            EndAt = Start.AddHours(8),
            RegistrationDeadline = Start.AddDays(-1),
            Status = EventStatus.Completed,
        };
        _session1 = new Session { Title = "Phiên 1", Event = _event, Venue = venue, StartAt = Start, EndAt = Start.AddHours(2), Capacity = 50 };
        _session2 = new Session { Title = "Phiên 2", Event = _event, Venue = venue, StartAt = Start.AddHours(2), EndAt = Start.AddHours(4), Capacity = 50 };
        _db.Sessions.AddRange(_session1, _session2);
        _db.SaveChanges();
    }

    public void Dispose() => _db.Dispose();

    private static FakeCurrentUser Organiser => new(OrganiserId, Role.Organiser);

    private static User NewUser(int id, Role role, string? name = null)
    {
        var user = new User { Id = id, Email = $"u{id}@example.com", FullName = name ?? $"User {id}", PasswordHash = "x" };
        user.Roles.Add(new UserRole { UserId = id, Role = role });
        return user;
    }

    private CertificateService Service(FakeCurrentUser user) => new(new CertificateRepository(_db), user, _time);

    /// <summary>Tạo 1 người với các lượt đăng ký theo thứ tự phiên 1, phiên 2.</summary>
    private int SeedParticipant(params RegistrationStatus[] statuses)
    {
        var id = _nextParticipantId++;
        _db.Users.Add(NewUser(id, Role.Participant, $"Người {id}"));
        var sessions = new[] { _session1, _session2 };
        for (var i = 0; i < statuses.Length; i++)
        {
            _db.Registrations.Add(new Registration
            {
                Code = $"C{id:D5}{i}",
                SessionId = sessions[i].Id,
                ParticipantId = id,
                Status = statuses[i],
                RegisteredAt = Start.AddDays(-3),
            });
        }

        _db.SaveChanges();
        return id;
    }

    private static async Task AssertAppExceptionAsync(string code, Func<Task> action)
    {
        var ex = await Assert.ThrowsAsync<AppException>(action);
        Assert.Equal(code, ex.Code);
    }

    private async Task<EligibilityItemDto> RowOfAsync(int participantId)
    {
        var result = await Service(Organiser).GetEligibilityAsync(_event.Id, new EligibilityQuery { PageSize = 100 }, CancellationToken.None);
        return Assert.Single(result.Items, i => i.ParticipantId == participantId);
    }

    [Fact]
    public async Task GetEligibilityAsync_NoAttended_NotEligible()
    {
        var absent = SeedParticipant(RegistrationStatus.Absent);

        var row = await RowOfAsync(absent);

        Assert.False(row.Eligible);
        Assert.Equal(0, row.AttendedSessions);
    }

    [Fact]
    public async Task GetEligibilityAsync_AttendedAndWaitlisted_CountsOnlyAttended()
    {
        var id = SeedParticipant(RegistrationStatus.Attended, RegistrationStatus.Waitlisted);

        var row = await RowOfAsync(id);

        Assert.True(row.Eligible);
        Assert.Equal(1, row.AttendedSessions);
    }

    [Fact]
    public async Task GetEligibilityAsync_OnlyConfirmedNotFinalized_NotEligible()
    {
        var id = SeedParticipant(RegistrationStatus.Confirmed);

        var row = await RowOfAsync(id);

        Assert.False(row.Eligible);
    }

    [Fact]
    public async Task GetEligibilityAsync_OnlyWaitlistedOrCancelled_NotListed()
    {
        SeedParticipant(RegistrationStatus.Waitlisted, RegistrationStatus.Cancelled);
        var attended = SeedParticipant(RegistrationStatus.Attended);

        var result = await Service(Organiser).GetEligibilityAsync(_event.Id, new EligibilityQuery(), CancellationToken.None);

        Assert.Equal(attended, Assert.Single(result.Items).ParticipantId);
    }

    [Fact]
    public async Task GetEligibilityAsync_EventNotCompleted_EveryoneNotEligible()
    {
        var id = SeedParticipant(RegistrationStatus.Attended);
        _event.Status = EventStatus.RegistrationClosed;
        _db.SaveChanges();

        var result = await Service(Organiser).GetEligibilityAsync(_event.Id, new EligibilityQuery(), CancellationToken.None);

        Assert.False(Assert.Single(result.Items, i => i.ParticipantId == id).Eligible);
        Assert.Equal(0, result.EligibleCount);
    }

    [Fact]
    public async Task GetEligibilityAsync_FilterEligible_ReturnsOnlyEligibleWithCounts()
    {
        var eligible = SeedParticipant(RegistrationStatus.Attended, RegistrationStatus.Absent);
        SeedParticipant(RegistrationStatus.Absent);

        var result = await Service(Organiser).GetEligibilityAsync(_event.Id, new EligibilityQuery { Eligible = true }, CancellationToken.None);

        Assert.Equal(eligible, Assert.Single(result.Items).ParticipantId);
        Assert.Equal(1, result.EligibleCount);
        Assert.Equal(0, result.IssuedCount);
    }

    [Fact]
    public async Task GetEligibilityAsync_OtherOrganiser_ThrowsForbidden()
    {
        await AssertAppExceptionAsync(ErrorCodes.Forbidden,
            () => Service(new FakeCurrentUser(OtherOrganiserId, Role.Organiser))
                .GetEligibilityAsync(_event.Id, new EligibilityQuery(), CancellationToken.None));
    }

    [Fact]
    public async Task IssueAsync_ThreeEligible_IssuesThreeThenZero()
    {
        for (var i = 0; i < 3; i++)
        {
            SeedParticipant(RegistrationStatus.Attended, RegistrationStatus.Attended);
        }

        SeedParticipant(RegistrationStatus.Absent);

        var first = await Service(Organiser).IssueAsync(_event.Id, CancellationToken.None);
        var second = await Service(Organiser).IssueAsync(_event.Id, CancellationToken.None);

        Assert.Equal(3, first.Issued);
        Assert.Equal(0, second.Issued);
        Assert.Equal(3, await _db.Certificates.CountAsync());
    }

    [Fact]
    public async Task IssueAsync_EventNotCompleted_ThrowsInvalidState()
    {
        SeedParticipant(RegistrationStatus.Attended);
        _event.Status = EventStatus.RegistrationClosed;
        _db.SaveChanges();

        await AssertAppExceptionAsync(ErrorCodes.InvalidState,
            () => Service(Organiser).IssueAsync(_event.Id, CancellationToken.None));
    }

    [Fact]
    public async Task IssueAsync_OtherOrganiser_ThrowsForbidden()
    {
        await AssertAppExceptionAsync(ErrorCodes.Forbidden,
            () => Service(new FakeCurrentUser(OtherOrganiserId, Role.Organiser)).IssueAsync(_event.Id, CancellationToken.None));
    }

    [Fact]
    public void FormatNumber_Id123IssuedIn2026_ReturnsSev2026000123()
    {
        Assert.Equal("SEV-2026-000123", CertificateService.FormatNumber(123, new DateTimeOffset(2026, 12, 21, 0, 0, 0, TimeSpan.Zero)));
    }

    [Fact]
    public async Task GetAsync_OtherParticipant_ThrowsForbidden()
    {
        var owner = SeedParticipant(RegistrationStatus.Attended);
        var other = SeedParticipant(RegistrationStatus.Attended);
        await Service(Organiser).IssueAsync(_event.Id, CancellationToken.None);
        var certificateId = _db.Certificates.Single(c => c.ParticipantId == owner).Id;

        await AssertAppExceptionAsync(ErrorCodes.Forbidden,
            () => Service(new FakeCurrentUser(other, Role.Participant)).GetAsync(certificateId, CancellationToken.None));
    }

    [Fact]
    public async Task GetAsync_OwnerAndOrganiser_SeeCertificate()
    {
        var owner = SeedParticipant(RegistrationStatus.Attended);
        await Service(Organiser).IssueAsync(_event.Id, CancellationToken.None);
        var certificateId = _db.Certificates.Single().Id;

        var mine = await Service(new FakeCurrentUser(owner, Role.Participant)).GetAsync(certificateId, CancellationToken.None);
        var byOrganiser = await Service(Organiser).GetAsync(certificateId, CancellationToken.None);

        Assert.Equal($"SEV-2026-{certificateId:D6}", mine.Number);
        Assert.Equal($"Người {owner}", mine.ParticipantName);
        Assert.Equal("CLB Công nghệ", mine.Organization);
        Assert.Equal("Workshop AI", byOrganiser.EventName);
    }

    [Fact]
    public async Task GetAsync_Unknown_ThrowsNotFound()
    {
        await AssertAppExceptionAsync(ErrorCodes.NotFound,
            () => Service(new FakeCurrentUser(AdminId, Role.Admin)).GetAsync(999, CancellationToken.None));
    }

    [Fact]
    public async Task ListMineAsync_ReturnsOnlyOwnCertificates()
    {
        var owner = SeedParticipant(RegistrationStatus.Attended);
        SeedParticipant(RegistrationStatus.Attended);
        await Service(Organiser).IssueAsync(_event.Id, CancellationToken.None);

        var mine = await Service(new FakeCurrentUser(owner, Role.Participant)).ListMineAsync(CancellationToken.None);

        var certificate = Assert.Single(mine);
        Assert.Equal(_event.Id, certificate.EventId);
        Assert.StartsWith("SEV-2026-", certificate.Number, StringComparison.Ordinal);
    }
}
