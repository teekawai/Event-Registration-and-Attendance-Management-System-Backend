using Microsoft.EntityFrameworkCore;
using SEvent.Common.Errors;
using SEvent.Dtos.Feedbacks;
using SEvent.Entities;
using SEvent.Models;
using SEvent.Repositories.Feedbacks;
using SEvent.Services.Feedbacks;
using SEvent.Tests.Infrastructure;

namespace SEvent.Tests.Feedbacks;

/// <summary>Tiêu chí chấp nhận của FR-PA-07, FR-OR-15, FR-SP-03 và BR-31, BR-32.</summary>
public sealed class FeedbackServiceTests : IDisposable
{
    private const int AdminId = 1;
    private const int OrganiserId = 2;
    private const int OtherOrganiserId = 3;
    private const int SpeakerId = 4;
    private const int OtherSpeakerId = 5;
    private const int ParticipantId = 10;

    private static readonly DateTimeOffset Now = new(2026, 12, 21, 0, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Start = new(2026, 12, 20, 1, 0, 0, TimeSpan.Zero);

    private readonly AppDbContext _db;
    private readonly FixedTimeProvider _time = new(Now);
    private readonly Session _session;
    private int _nextParticipantId = 100;

    public FeedbackServiceTests()
    {
        _db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);
        _db.Users.AddRange(
            NewUser(AdminId, Role.Admin),
            NewUser(OrganiserId, Role.Organiser),
            NewUser(OtherOrganiserId, Role.Organiser),
            NewUser(SpeakerId, Role.Participant, Role.Speaker),
            NewUser(OtherSpeakerId, Role.Participant, Role.Speaker),
            NewUser(ParticipantId, Role.Participant));
        var category = new Category { Name = "Hội thảo" };
        var venue = new Venue { Name = "Hội trường A", Address = "A", Capacity = 200 };
        var ev = new Event
        {
            Name = "Workshop",
            Category = category,
            OrganiserId = OrganiserId,
            StartAt = Start,
            EndAt = Start.AddHours(8),
            RegistrationDeadline = Start.AddDays(-1),
            Status = EventStatus.Completed,
        };
        _session = new Session { Title = "Phiên 1", Event = ev, Venue = venue, StartAt = Start, EndAt = Start.AddHours(2), Capacity = 50 };
        _session.Speakers.Add(new SessionSpeaker { UserId = SpeakerId });
        _db.Sessions.Add(_session);
        _db.SaveChanges();
    }

    public void Dispose() => _db.Dispose();

    private static FakeCurrentUser Participant => new(ParticipantId, Role.Participant);

    private static User NewUser(int id, params Role[] roles)
    {
        var user = new User { Id = id, Email = $"u{id}@example.com", FullName = $"User {id}", PasswordHash = "x" };
        foreach (var role in roles)
        {
            user.Roles.Add(new UserRole { UserId = id, Role = role });
        }

        return user;
    }

    private FeedbackService Service(FakeCurrentUser user) => new(new FeedbackRepository(_db), user, _time);

    private Registration SeedRegistration(RegistrationStatus status, int? participantId = null)
    {
        var id = participantId ?? _nextParticipantId++;
        if (_db.Users.Find(id) is null)
        {
            _db.Users.Add(NewUser(id, Role.Participant));
        }

        var registration = new Registration
        {
            Code = $"C{id:D7}",
            SessionId = _session.Id,
            ParticipantId = id,
            Status = status,
            RegisteredAt = Start.AddDays(-3),
        };
        _db.Registrations.Add(registration);
        _db.SaveChanges();
        return registration;
    }

    private void SeedFeedback(int rating, DateTimeOffset? createdAt = null)
    {
        var registration = SeedRegistration(RegistrationStatus.Attended);
        _db.Feedbacks.Add(new Feedback { RegistrationId = registration.Id, Rating = (short)rating, CreatedAt = createdAt ?? Now });
        _db.SaveChanges();
    }

    private static CreateFeedbackRequest Rate(int rating, string? comment = null) => new() { Rating = rating, Comment = comment };

    private static async Task AssertAppExceptionAsync(string code, Func<Task> action)
    {
        var ex = await Assert.ThrowsAsync<AppException>(action);
        Assert.Equal(code, ex.Code);
    }

    [Fact]
    public async Task CreateAsync_Attended_SavesFeedback()
    {
        var registration = SeedRegistration(RegistrationStatus.Attended, ParticipantId);

        var created = await Service(Participant).CreateAsync(registration.Id, Rate(5, "  Rất hay  "), CancellationToken.None);

        Assert.Equal(5, created.Rating);
        Assert.Equal("Rất hay", created.Comment);
        Assert.Equal(_session.Id, created.SessionId);
        Assert.Equal(Now, created.CreatedAt);
        Assert.Equal(1, await _db.Feedbacks.CountAsync());
    }

    [Fact]
    public async Task CreateAsync_Absent_ThrowsInvalidState()
    {
        var registration = SeedRegistration(RegistrationStatus.Absent, ParticipantId);

        await AssertAppExceptionAsync(ErrorCodes.InvalidState,
            () => Service(Participant).CreateAsync(registration.Id, Rate(4), CancellationToken.None));
    }

    [Fact]
    public async Task CreateAsync_SecondTime_ThrowsConflict()
    {
        var registration = SeedRegistration(RegistrationStatus.Attended, ParticipantId);
        await Service(Participant).CreateAsync(registration.Id, Rate(4), CancellationToken.None);

        await AssertAppExceptionAsync(ErrorCodes.Conflict,
            () => Service(Participant).CreateAsync(registration.Id, Rate(5), CancellationToken.None));
    }

    [Fact]
    public async Task CreateAsync_OtherParticipantsRegistration_ThrowsForbidden()
    {
        var registration = SeedRegistration(RegistrationStatus.Attended);

        await AssertAppExceptionAsync(ErrorCodes.Forbidden,
            () => Service(Participant).CreateAsync(registration.Id, Rate(4), CancellationToken.None));
    }

    [Fact]
    public async Task CreateAsync_EventCancelled_ThrowsInvalidState()
    {
        var registration = SeedRegistration(RegistrationStatus.Attended, ParticipantId);
        _session.Event.Status = EventStatus.Cancelled;
        _db.SaveChanges();

        await AssertAppExceptionAsync(ErrorCodes.InvalidState,
            () => Service(Participant).CreateAsync(registration.Id, Rate(4), CancellationToken.None));
    }

    [Fact]
    public async Task CreateAsync_UnknownRegistration_ThrowsNotFound()
    {
        await AssertAppExceptionAsync(ErrorCodes.NotFound,
            () => Service(Participant).CreateAsync(999, Rate(4), CancellationToken.None));
    }

    [Fact]
    public async Task ListBySessionAsync_Ratings544_AverageIs4Point33()
    {
        SeedFeedback(5);
        SeedFeedback(4);
        SeedFeedback(4);

        var result = await Service(new FakeCurrentUser(OrganiserId, Role.Organiser))
            .ListBySessionAsync(_session.Id, new FeedbackQuery(), CancellationToken.None);

        Assert.Equal(4.33m, result.AverageRating);
        Assert.Equal(3, result.FeedbackCount);
        Assert.All(result.Items, i => Assert.NotNull(i.ParticipantName));
    }

    [Fact]
    public async Task ListBySessionAsync_NoFeedback_AverageIsNull()
    {
        var result = await Service(new FakeCurrentUser(AdminId, Role.Admin))
            .ListBySessionAsync(_session.Id, new FeedbackQuery(), CancellationToken.None);

        Assert.Null(result.AverageRating);
        Assert.Equal(0, result.FeedbackCount);
        Assert.Empty(result.Items);
    }

    [Fact]
    public async Task ListBySessionAsync_AssignedSpeaker_HidesParticipantName()
    {
        SeedFeedback(5);
        SeedFeedback(3);

        var result = await Service(new FakeCurrentUser(SpeakerId, Role.Participant, Role.Speaker))
            .ListBySessionAsync(_session.Id, new FeedbackQuery(), CancellationToken.None);

        Assert.Equal(2, result.Items.Count);
        Assert.All(result.Items, i => Assert.Null(i.ParticipantName));
    }

    [Fact]
    public async Task ListBySessionAsync_SpeakerNotAssigned_ThrowsForbidden()
    {
        await AssertAppExceptionAsync(ErrorCodes.Forbidden,
            () => Service(new FakeCurrentUser(OtherSpeakerId, Role.Participant, Role.Speaker))
                .ListBySessionAsync(_session.Id, new FeedbackQuery(), CancellationToken.None));
    }

    [Fact]
    public async Task ListBySessionAsync_OtherOrganiser_ThrowsForbidden()
    {
        await AssertAppExceptionAsync(ErrorCodes.Forbidden,
            () => Service(new FakeCurrentUser(OtherOrganiserId, Role.Organiser))
                .ListBySessionAsync(_session.Id, new FeedbackQuery(), CancellationToken.None));
    }

    [Fact]
    public async Task ListBySessionAsync_UnknownSession_ThrowsNotFound()
    {
        await AssertAppExceptionAsync(ErrorCodes.NotFound,
            () => Service(new FakeCurrentUser(AdminId, Role.Admin))
                .ListBySessionAsync(999, new FeedbackQuery(), CancellationToken.None));
    }

    [Fact]
    public async Task ListBySessionAsync_FilterRatingSortedNewestFirst_KeepsSessionAverage()
    {
        SeedFeedback(4, Now.AddHours(-2));
        SeedFeedback(5, Now.AddHours(-1));
        SeedFeedback(4, Now);

        var result = await Service(new FakeCurrentUser(AdminId, Role.Admin))
            .ListBySessionAsync(_session.Id, new FeedbackQuery { Rating = 4 }, CancellationToken.None);

        Assert.Equal(2, result.TotalCount);
        Assert.Equal([Now, Now.AddHours(-2)], result.Items.Select(i => i.CreatedAt));
        Assert.Equal(4.33m, result.AverageRating);
        Assert.Equal(3, result.FeedbackCount);
    }
}
