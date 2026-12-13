using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using SEvent.Common.Errors;
using SEvent.Dtos.Sessions;
using SEvent.Entities;
using SEvent.Models;
using SEvent.Repositories.Events;
using SEvent.Repositories.Registrations;
using SEvent.Repositories.Sessions;
using SEvent.Services.Events;
using SEvent.Services.Registrations;
using SEvent.Services.Sessions;
using SEvent.Tests.Infrastructure;

namespace SEvent.Tests.Sessions;

/// <summary>Tiêu chí chấp nhận của FR-OR-03 và BR-17…BR-21, BR-23.</summary>
public sealed class SessionServiceTests : IDisposable
{
    private const int AdminId = 1;
    private const int OrganiserId = 2;
    private const int OtherOrganiserId = 3;

    private static readonly DateTimeOffset Now = new(2026, 12, 10, 1, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Start = new(2026, 12, 20, 1, 0, 0, TimeSpan.Zero);

    private readonly AppDbContext _db;
    private readonly FixedTimeProvider _time = new(Now);
    private readonly Venue _hallA = new() { Name = "Hội trường A", Address = "A", Capacity = 200 };
    private readonly Venue _hallB = new() { Name = "Hội trường B", Address = "B", Capacity = 50 };
    private readonly Category _category = new() { Name = "Hội thảo" };
    private readonly Event _event;
    private int _nextParticipantId = 100;

    public SessionServiceTests()
    {
        _db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options);
        _db.Users.AddRange(
            NewUser(AdminId, Role.Admin),
            NewUser(OrganiserId, Role.Organiser),
            NewUser(OtherOrganiserId, Role.Organiser));
        _db.Venues.AddRange(_hallA, _hallB);
        _event = NewEvent(EventStatus.Published);
        _db.SaveChanges();
    }

    public void Dispose() => _db.Dispose();

    private static FakeCurrentUser Organiser => new(OrganiserId, Role.Organiser);

    private static User NewUser(int id, Role role)
    {
        var user = new User { Id = id, Email = $"u{id}@example.com", FullName = $"User {id}", PasswordHash = "x" };
        user.Roles.Add(new UserRole { UserId = id, Role = role });
        return user;
    }

    private Event NewEvent(EventStatus status)
    {
        var ev = new Event
        {
            Name = $"Sự kiện {status}",
            Category = _category,
            OrganiserId = OrganiserId,
            StartAt = Start,
            EndAt = Start.AddHours(8),
            RegistrationDeadline = Start.AddDays(-1),
            Status = status,
        };
        _db.Events.Add(ev);
        return ev;
    }

    private Session NewSession(Event ev, int fromHour, int toHour, int capacity = 100, Venue? venue = null)
    {
        var session = new Session
        {
            Title = $"Phiên {fromHour}h",
            Event = ev,
            Venue = venue ?? _hallA,
            StartAt = Start.AddHours(fromHour),
            EndAt = Start.AddHours(toHour),
            Capacity = capacity,
        };
        _db.Sessions.Add(session);
        _db.SaveChanges();
        return session;
    }

    private void AddRegistrations(Session session, RegistrationStatus status, int count)
    {
        for (var i = 0; i < count; i++)
        {
            var id = _nextParticipantId++;
            _db.Users.Add(NewUser(id, Role.Participant));
            _db.Registrations.Add(new Registration
            {
                Session = session,
                ParticipantId = id,
                Code = $"CODE{id}",
                Status = status,
                RegisteredAt = Now.AddMinutes(id),
            });
        }

        _db.SaveChanges();
    }

    private SessionService Service(FakeCurrentUser user)
    {
        var events = new EventRepository(_db);
        return new SessionService(
            new SessionRepository(_db),
            events,
            new EventService(events, user, _time),
            new RegistrationService(new RegistrationRepository(_db), user, _time),
            user,
            _time);
    }

    private SessionRequest Request(int fromHour, int toHour, int capacity = 100, Venue? venue = null) => new()
    {
        Title = "Phiên mới",
        VenueId = (venue ?? _hallA).Id,
        StartAt = Start.AddHours(fromHour),
        EndAt = Start.AddHours(toHour),
        Capacity = capacity,
    };

    private static async Task AssertAppExceptionAsync(string code, Func<Task> action)
    {
        var ex = await Assert.ThrowsAsync<AppException>(action);
        Assert.Equal(code, ex.Code);
    }

    [Fact]
    public async Task CreateAsync_OverlapSameVenue_ThrowsScheduleConflict()
    {
        NewSession(_event, 0, 2);

        await AssertAppExceptionAsync(ErrorCodes.ScheduleConflict,
            () => Service(Organiser).CreateAsync(_event.Id, Request(1, 3), CancellationToken.None));
    }

    [Fact]
    public async Task CreateAsync_StartsWhenOtherEnds_Succeeds()
    {
        NewSession(_event, 0, 2);

        var created = await Service(Organiser).CreateAsync(_event.Id, Request(2, 4), CancellationToken.None);

        Assert.Equal(Start.AddHours(2), created.StartAt);
        Assert.Equal(100, created.AvailableSeats);
    }

    [Fact]
    public async Task CreateAsync_OverlapInCancelledEvent_Succeeds()
    {
        NewSession(NewEvent(EventStatus.Cancelled), 0, 2);

        var created = await Service(Organiser).CreateAsync(_event.Id, Request(0, 2), CancellationToken.None);

        Assert.Equal("Phiên mới", created.Title);
    }

    [Fact]
    public async Task CreateAsync_OverlapOtherVenue_Succeeds()
    {
        NewSession(_event, 0, 2);

        var created = await Service(Organiser).CreateAsync(_event.Id, Request(0, 2, venue: _hallB, capacity: 50), CancellationToken.None);

        Assert.Equal(_hallB.Id, created.VenueId);
    }

    [Theory]
    [InlineData(-1, 1)]
    [InlineData(7, 9)]
    [InlineData(3, 3)]
    public async Task CreateAsync_OutsideEventOrEmpty_ThrowsValidation(int fromHour, int toHour)
    {
        await AssertAppExceptionAsync(ErrorCodes.ValidationFailed,
            () => Service(Organiser).CreateAsync(_event.Id, Request(fromHour, toHour), CancellationToken.None));
    }

    [Fact]
    public async Task CreateAsync_CapacityOverVenue_ThrowsValidation()
    {
        await AssertAppExceptionAsync(ErrorCodes.ValidationFailed,
            () => Service(Organiser).CreateAsync(_event.Id, Request(0, 2, capacity: 51, venue: _hallB), CancellationToken.None));
    }

    [Fact]
    public async Task CreateAsync_DeletedVenue_ThrowsNotFound()
    {
        _hallB.IsDeleted = true;
        _db.SaveChanges();

        await AssertAppExceptionAsync(ErrorCodes.NotFound,
            () => Service(Organiser).CreateAsync(_event.Id, Request(0, 2, capacity: 10, venue: _hallB), CancellationToken.None));
    }

    [Theory]
    [InlineData(EventStatus.RegistrationClosed)]
    [InlineData(EventStatus.Completed)]
    [InlineData(EventStatus.Cancelled)]
    public async Task CreateAsync_EventNotDraftOrPublished_ThrowsInvalidState(EventStatus status)
    {
        var ev = NewEvent(status);
        _db.SaveChanges();

        await AssertAppExceptionAsync(ErrorCodes.InvalidState,
            () => Service(Organiser).CreateAsync(ev.Id, Request(0, 2), CancellationToken.None));
    }

    [Fact]
    public async Task CreateAsync_OtherOrganiser_ThrowsForbidden()
    {
        await AssertAppExceptionAsync(ErrorCodes.Forbidden,
            () => Service(new FakeCurrentUser(OtherOrganiserId, Role.Organiser))
                .CreateAsync(_event.Id, Request(0, 2), CancellationToken.None));
    }

    [Fact]
    public async Task CreateAsync_Admin_Succeeds()
    {
        var created = await Service(new FakeCurrentUser(AdminId, Role.Admin))
            .CreateAsync(_event.Id, Request(0, 2), CancellationToken.None);

        Assert.True(created.Id > 0);
    }

    [Fact]
    public async Task UpdateAsync_IncreaseCapacityWithWaitlist_PromotesEarliestTwo()
    {
        var session = NewSession(_event, 0, 2, capacity: 2);
        AddRegistrations(session, RegistrationStatus.Confirmed, 2);
        AddRegistrations(session, RegistrationStatus.Waitlisted, 3);

        var updated = await Service(Organiser).UpdateAsync(session.Id, Request(0, 2, capacity: 4), CancellationToken.None);

        Assert.Equal(4, updated.ConfirmedCount);
        Assert.Equal(1, updated.WaitlistCount);
        var promoted = _db.Registrations.Where(r => r.SessionId == session.Id && r.Status == RegistrationStatus.Confirmed)
            .OrderBy(r => r.RegisteredAt).Skip(2).ToList();
        Assert.All(promoted, r => Assert.Equal(
            RegistrationService.PromotedNote,
            _db.RegistrationStatusHistory.Single(h => h.RegistrationId == r.Id).Note));
        Assert.Equal(RegistrationStatus.Waitlisted,
            _db.Registrations.Where(r => r.SessionId == session.Id).OrderBy(r => r.RegisteredAt).Last().Status);
    }

    [Fact]
    public async Task UpdateAsync_CapacityBelowOccupied_ThrowsInvalidState()
    {
        var session = NewSession(_event, 0, 2, capacity: 3);
        AddRegistrations(session, RegistrationStatus.Confirmed, 2);
        AddRegistrations(session, RegistrationStatus.Attended, 1);

        await AssertAppExceptionAsync(ErrorCodes.InvalidState,
            () => Service(Organiser).UpdateAsync(session.Id, Request(0, 2, capacity: 2), CancellationToken.None));
    }

    [Fact]
    public async Task UpdateAsync_SameTimeAsItself_DoesNotConflict()
    {
        var session = NewSession(_event, 0, 2);

        var updated = await Service(Organiser).UpdateAsync(session.Id, Request(0, 3), CancellationToken.None);

        Assert.Equal(Start.AddHours(3), updated.EndAt);
    }

    [Fact]
    public async Task UpdateAsync_MissingSession_ThrowsNotFound()
    {
        await AssertAppExceptionAsync(ErrorCodes.NotFound,
            () => Service(Organiser).UpdateAsync(999, Request(0, 2), CancellationToken.None));
    }

    [Fact]
    public async Task DeleteAsync_CancelledRegistrationOnly_ThrowsConflict()
    {
        var session = NewSession(_event, 0, 2);
        AddRegistrations(session, RegistrationStatus.Cancelled, 1);

        await AssertAppExceptionAsync(ErrorCodes.Conflict,
            () => Service(Organiser).DeleteAsync(session.Id, CancellationToken.None));
    }

    [Fact]
    public async Task DeleteAsync_NoRegistrations_RemovesSession()
    {
        var session = NewSession(_event, 0, 2);

        await Service(Organiser).DeleteAsync(session.Id, CancellationToken.None);

        Assert.False(_db.Sessions.Any(s => s.Id == session.Id));
    }

    [Fact]
    public async Task ListAsync_DraftEventAsGuest_ThrowsNotFound()
    {
        var draft = NewEvent(EventStatus.Draft);
        NewSession(draft, 0, 2);

        await AssertAppExceptionAsync(ErrorCodes.NotFound,
            () => Service(FakeCurrentUser.Guest).ListAsync(draft.Id, CancellationToken.None));
    }

    [Fact]
    public async Task ListAsync_PublishedEvent_ReturnsSessionsByStartTime()
    {
        NewSession(_event, 4, 6);
        NewSession(_event, 0, 2);

        var list = await Service(FakeCurrentUser.Guest).ListAsync(_event.Id, CancellationToken.None);

        Assert.Equal([Start, Start.AddHours(4)], list.Select(s => s.StartAt));
    }
}
