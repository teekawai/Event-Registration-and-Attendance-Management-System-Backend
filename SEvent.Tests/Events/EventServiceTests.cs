using Microsoft.EntityFrameworkCore;
using SEvent.Common.Errors;
using SEvent.Dtos.Events;
using SEvent.Entities;
using SEvent.Models;
using SEvent.Repositories.Events;
using SEvent.Services.Events;
using SEvent.Tests.Infrastructure;

namespace SEvent.Tests.Events;

/// <summary>Tiêu chí chấp nhận của FR-AD-06, FR-AD-07, FR-OR-01, FR-OR-02, FR-PA-02, FR-PA-03.</summary>
public sealed class EventServiceTests : IDisposable
{
    private const int AdminId = 1;
    private const int OrganiserId = 2;
    private const int OtherOrganiserId = 3;
    private const int CategoryId = 1;
    private const int VenueId = 1;

    private static readonly DateTimeOffset Now = new(2026, 12, 7, 0, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Start = new(2026, 12, 20, 1, 0, 0, TimeSpan.Zero);

    private readonly AppDbContext _db;
    private readonly FixedTimeProvider _time = new(Now);
    private int _nextParticipantId = 100;

    public EventServiceTests()
    {
        _db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);
        _db.Users.AddRange(
            NewUser(AdminId, Role.Admin),
            NewUser(OrganiserId, Role.Organiser),
            NewUser(OtherOrganiserId, Role.Organiser));
        _db.Categories.Add(new Category { Id = CategoryId, Name = "Hội thảo" });
        _db.Venues.Add(new Venue { Id = VenueId, Name = "Hội trường A", Address = "A", Capacity = 200 });
        _db.SaveChanges();
    }

    public void Dispose() => _db.Dispose();

    private static User NewUser(int id, Role role)
    {
        var user = new User { Id = id, Email = $"u{id}@example.com", FullName = $"User {id}", PasswordHash = "x" };
        user.Roles.Add(new UserRole { UserId = id, Role = role });
        return user;
    }

    private EventService Service(FakeCurrentUser user) => new(new EventRepository(_db), user, _time);

    private static FakeCurrentUser Admin => new(AdminId, Role.Admin);

    private static FakeCurrentUser Organiser => new(OrganiserId, Role.Organiser);

    private static CreateEventRequest NewRequest(DateTimeOffset? startAt = null, DateTimeOffset? deadline = null)
    {
        var start = startAt ?? Start;
        return new CreateEventRequest
        {
            Name = "Ngày hội việc làm",
            CategoryId = CategoryId,
            OrganiserId = OrganiserId,
            StartAt = start,
            EndAt = start.AddHours(8),
            RegistrationDeadline = deadline ?? start.AddDays(-1),
        };
    }

    private Event SeedEvent(EventStatus status, int organiserId = OrganiserId, int sessions = 0)
    {
        var entity = new Event
        {
            Name = $"Sự kiện {status}",
            CategoryId = CategoryId,
            OrganiserId = organiserId,
            StartAt = Start,
            EndAt = Start.AddHours(8),
            RegistrationDeadline = Start.AddDays(-1),
            Status = status,
        };
        for (var i = 0; i < sessions; i++)
        {
            entity.Sessions.Add(new Session
            {
                Title = $"Phiên {i + 1}",
                VenueId = VenueId,
                StartAt = Start.AddHours(i * 2),
                EndAt = Start.AddHours((i * 2) + 2),
                Capacity = 50,
            });
        }

        _db.Events.Add(entity);
        _db.SaveChanges();
        return entity;
    }

    private void SeedRegistrations(Session session, RegistrationStatus status, int count)
    {
        for (var i = 0; i < count; i++)
        {
            var participantId = _nextParticipantId++;
            _db.Users.Add(NewUser(participantId, Role.Participant));
            _db.Registrations.Add(new Registration
            {
                Code = $"CODE{participantId}",
                SessionId = session.Id,
                ParticipantId = participantId,
                Status = status,
                RegisteredAt = Now,
            });
        }

        _db.SaveChanges();
    }

    private static async Task<AppException> AssertAppExceptionAsync(string code, Func<Task> action)
    {
        var ex = await Assert.ThrowsAsync<AppException>(action);
        Assert.Equal(code, ex.Code);
        return ex;
    }

    [Fact]
    public async Task CreateAsync_StartAtInPast_ThrowsValidationFailed()
    {
        var ex = await AssertAppExceptionAsync(ErrorCodes.ValidationFailed,
            () => Service(Admin).CreateAsync(NewRequest(startAt: Now.AddHours(-1)), CancellationToken.None));

        Assert.Equal(400, ex.Status);
        Assert.NotNull(ex.Errors);
        Assert.True(ex.Errors.ContainsKey("startAt"));
    }

    [Fact]
    public async Task CreateAsync_DeadlineAfterStartAt_ThrowsValidationFailed()
    {
        var ex = await AssertAppExceptionAsync(ErrorCodes.ValidationFailed,
            () => Service(Admin).CreateAsync(NewRequest(deadline: Start.AddHours(1)), CancellationToken.None));

        Assert.NotNull(ex.Errors);
        Assert.True(ex.Errors.ContainsKey("registrationDeadline"));
    }

    [Fact]
    public async Task CreateAsync_OrganiserIdIsNotOrganiser_ThrowsNotFound()
    {
        var request = NewRequest();
        request.OrganiserId = AdminId;

        await AssertAppExceptionAsync(ErrorCodes.NotFound,
            () => Service(Admin).CreateAsync(request, CancellationToken.None));
    }

    [Fact]
    public async Task CreateAsync_Valid_CreatesDraftWithOneHistoryRow()
    {
        var created = await Service(Admin).CreateAsync(NewRequest(), CancellationToken.None);

        Assert.Equal(EventStatus.Draft, created.Status);
        var history = await Service(Admin).GetStatusHistoryAsync(created.Id, CancellationToken.None);
        var row = Assert.Single(history);
        Assert.Null(row.FromStatus);
        Assert.Equal(EventStatus.Draft, row.ToStatus);
        Assert.Equal(AdminId, row.ChangedById);
    }

    [Fact]
    public async Task ListAsync_GuestRequestsDraft_ReturnsOnlyPublicEvents()
    {
        SeedEvent(EventStatus.Draft);
        SeedEvent(EventStatus.Cancelled);
        var published = SeedEvent(EventStatus.Published);

        var all = await Service(FakeCurrentUser.Guest).ListAsync(new EventQuery(), CancellationToken.None);
        var draft = await Service(FakeCurrentUser.Guest).ListAsync(new EventQuery { Status = EventStatus.Draft }, CancellationToken.None);

        Assert.Equal(published.Id, Assert.Single(all.Items).Id);
        Assert.Empty(draft.Items);
    }

    [Fact]
    public async Task ListAsync_Organiser_ReturnsOwnEventsInAnyStatusAndOthersPublic()
    {
        var own = SeedEvent(EventStatus.Draft);
        var othersPublished = SeedEvent(EventStatus.Published, OtherOrganiserId);
        SeedEvent(EventStatus.Draft, OtherOrganiserId);

        var result = await Service(Organiser).ListAsync(new EventQuery(), CancellationToken.None);

        Assert.Equal([own.Id, othersPublished.Id], result.Items.Select(e => e.Id).Order());
    }

    [Fact]
    public async Task ListAsync_FromToVietnamDate_FiltersByLocalStartDate()
    {
        // 20/12 01:00 UTC = 20/12 08:00 giờ VN
        SeedEvent(EventStatus.Published);

        var same = await Service(Admin).ListAsync(
            new EventQuery { From = new DateOnly(2026, 12, 20), To = new DateOnly(2026, 12, 20) }, CancellationToken.None);
        var before = await Service(Admin).ListAsync(
            new EventQuery { To = new DateOnly(2026, 12, 19) }, CancellationToken.None);

        Assert.Single(same.Items);
        Assert.Empty(before.Items);
    }

    [Fact]
    public async Task GetAsync_DraftAsGuest_ThrowsNotFound()
    {
        var draft = SeedEvent(EventStatus.Draft);

        await AssertAppExceptionAsync(ErrorCodes.NotFound,
            () => Service(FakeCurrentUser.Guest).GetAsync(draft.Id, CancellationToken.None));
    }

    [Fact]
    public async Task GetAsync_DraftOfOtherOrganiser_ThrowsForbidden()
    {
        var draft = SeedEvent(EventStatus.Draft, OtherOrganiserId);

        await AssertAppExceptionAsync(ErrorCodes.Forbidden,
            () => Service(Organiser).GetAsync(draft.Id, CancellationToken.None));
    }

    [Fact]
    public async Task GetAsync_Session98Of100Taken_ShowsTwoSeatsLeft()
    {
        var published = SeedEvent(EventStatus.Published, sessions: 1);
        var session = published.Sessions.Single();
        session.Capacity = 100;
        SeedRegistrations(session, RegistrationStatus.Confirmed, 90);
        SeedRegistrations(session, RegistrationStatus.Attended, 8);
        SeedRegistrations(session, RegistrationStatus.Waitlisted, 1);

        var detail = await Service(FakeCurrentUser.Guest).GetAsync(published.Id, CancellationToken.None);

        var dto = Assert.Single(detail.Sessions);
        Assert.Equal(2, dto.AvailableSeats);
        Assert.Equal(1, dto.WaitlistCount);
    }

    [Fact]
    public async Task ListAsync_OneSessionOverCapacity_DoesNotSubtractFromOtherSessions()
    {
        var published = SeedEvent(EventStatus.Published, sessions: 2);
        var full = published.Sessions.First();
        full.Capacity = 10;
        SeedRegistrations(full, RegistrationStatus.Confirmed, 12);

        var result = await Service(FakeCurrentUser.Guest).ListAsync(new EventQuery(), CancellationToken.None);

        Assert.Equal(50, Assert.Single(result.Items).AvailableSeats);
    }

    [Fact]
    public async Task UpdateAsync_RegistrationClosed_ThrowsInvalidState()
    {
        var closed = SeedEvent(EventStatus.RegistrationClosed);

        await AssertAppExceptionAsync(ErrorCodes.InvalidState,
            () => Service(Organiser).UpdateAsync(closed.Id, UpdateFrom(closed, name: "Tên mới"), CancellationToken.None));
    }

    [Fact]
    public async Task UpdateAsync_OtherOrganisersEvent_ThrowsForbidden()
    {
        var other = SeedEvent(EventStatus.Draft, OtherOrganiserId);

        await AssertAppExceptionAsync(ErrorCodes.Forbidden,
            () => Service(Organiser).UpdateAsync(other.Id, UpdateFrom(other), CancellationToken.None));
    }

    [Fact]
    public async Task UpdateAsync_PublishedTimeLeavesSessionOutside_ThrowsInvalidState()
    {
        var published = SeedEvent(EventStatus.Published, sessions: 2);
        var request = UpdateFrom(published);
        request.EndAt = Start.AddHours(3);

        await AssertAppExceptionAsync(ErrorCodes.InvalidState,
            () => Service(Organiser).UpdateAsync(published.Id, request, CancellationToken.None));
    }

    [Fact]
    public async Task UpdateAsync_DraftTimeLeavesSessionOutside_ThrowsInvalidState()
    {
        var draft = SeedEvent(EventStatus.Draft, sessions: 2);
        var request = UpdateFrom(draft);
        request.EndAt = Start.AddHours(3);

        await AssertAppExceptionAsync(ErrorCodes.InvalidState,
            () => Service(Organiser).UpdateAsync(draft.Id, request, CancellationToken.None));
    }

    [Fact]
    public async Task UpdateAsync_OrganiserSendsOrganiserId_IgnoresIt()
    {
        var own = SeedEvent(EventStatus.Draft);
        var request = UpdateFrom(own);
        request.OrganiserId = OtherOrganiserId;

        var updated = await Service(Organiser).UpdateAsync(own.Id, request, CancellationToken.None);

        Assert.Equal(OrganiserId, updated.Organiser.Id);
    }

    [Fact]
    public async Task UpdateAsync_AdminChangesOrganiser_OldOrganiserNoLongerSeesEvent()
    {
        var own = SeedEvent(EventStatus.Draft);
        var request = UpdateFrom(own);
        request.OrganiserId = OtherOrganiserId;

        await Service(Admin).UpdateAsync(own.Id, request, CancellationToken.None);
        var list = await Service(Organiser).ListAsync(new EventQuery(), CancellationToken.None);

        Assert.Empty(list.Items);
    }

    [Fact]
    public async Task DeleteAsync_Published_ThrowsInvalidState()
    {
        var published = SeedEvent(EventStatus.Published);

        await AssertAppExceptionAsync(ErrorCodes.InvalidState,
            () => Service(Admin).DeleteAsync(published.Id, CancellationToken.None));
    }

    [Fact]
    public async Task DeleteAsync_DraftWithTwoSessions_RemovesEventAndSessions()
    {
        var draft = SeedEvent(EventStatus.Draft, sessions: 2);

        await Service(Admin).DeleteAsync(draft.Id, CancellationToken.None);

        Assert.False(await _db.Events.AnyAsync(e => e.Id == draft.Id));
        Assert.False(await _db.Sessions.AnyAsync(s => s.EventId == draft.Id));
    }

    [Fact]
    public async Task ChangeStatusAsync_DraftWithoutSessions_ThrowsInvalidState()
    {
        var draft = SeedEvent(EventStatus.Draft);

        await AssertAppExceptionAsync(ErrorCodes.InvalidState,
            () => Service(Organiser).ChangeStatusAsync(draft.Id, To(EventStatus.Published), CancellationToken.None));
    }

    [Fact]
    public async Task ChangeStatusAsync_DraftWithSession_PublishesAndBecomesPublic()
    {
        var draft = SeedEvent(EventStatus.Draft, sessions: 1);

        var result = await Service(Organiser).ChangeStatusAsync(draft.Id, To(EventStatus.Published), CancellationToken.None);
        var guestList = await Service(FakeCurrentUser.Guest).ListAsync(new EventQuery(), CancellationToken.None);

        Assert.Equal(EventStatus.Published, result.Status);
        Assert.Equal(draft.Id, Assert.Single(guestList.Items).Id);
        var history = await Service(Organiser).GetStatusHistoryAsync(draft.Id, CancellationToken.None);
        Assert.Equal(EventStatus.Draft, history[0].FromStatus);
        Assert.Equal(EventStatus.Published, history[0].ToStatus);
    }

    [Fact]
    public async Task ChangeStatusAsync_PublishedToDraft_ThrowsInvalidState()
    {
        var published = SeedEvent(EventStatus.Published, sessions: 1);

        await AssertAppExceptionAsync(ErrorCodes.InvalidState,
            () => Service(Organiser).ChangeStatusAsync(published.Id, To(EventStatus.Draft), CancellationToken.None));
    }

    [Fact]
    public async Task ChangeStatusAsync_CompletedBeforeEndAt_ThrowsInvalidState()
    {
        var closed = SeedEvent(EventStatus.RegistrationClosed, sessions: 1);

        await AssertAppExceptionAsync(ErrorCodes.InvalidState,
            () => Service(Organiser).ChangeStatusAsync(closed.Id, To(EventStatus.Completed), CancellationToken.None));
    }

    [Fact]
    public async Task ChangeStatusAsync_CompletedAfterEndAt_Completes()
    {
        var closed = SeedEvent(EventStatus.RegistrationClosed, sessions: 1);
        _time.Now = closed.EndAt;

        var result = await Service(Organiser).ChangeStatusAsync(closed.Id, To(EventStatus.Completed), CancellationToken.None);

        Assert.Equal(EventStatus.Completed, result.Status);
    }

    [Fact]
    public async Task ChangeStatusAsync_CompletedWithConfirmed_MarksAbsentWithHistory()
    {
        var closed = SeedEvent(EventStatus.RegistrationClosed, sessions: 2);
        var sessions = closed.Sessions.ToList();
        SeedRegistrations(sessions[0], RegistrationStatus.Confirmed, 2);
        SeedRegistrations(sessions[1], RegistrationStatus.Confirmed, 1);
        SeedRegistrations(sessions[0], RegistrationStatus.Attended, 2);
        SeedRegistrations(sessions[1], RegistrationStatus.Waitlisted, 1);
        _time.Now = closed.EndAt;

        await Service(Organiser).ChangeStatusAsync(closed.Id, To(EventStatus.Completed), CancellationToken.None);

        Assert.Equal(3, await _db.Registrations.CountAsync(r => r.Status == RegistrationStatus.Absent));
        Assert.Equal(2, await _db.Registrations.CountAsync(r => r.Status == RegistrationStatus.Attended));
        Assert.Equal(1, await _db.Registrations.CountAsync(r => r.Status == RegistrationStatus.Waitlisted));
        var history = await _db.RegistrationStatusHistory.ToListAsync();
        Assert.Equal(3, history.Count);
        Assert.All(history, h =>
        {
            Assert.Equal(RegistrationStatus.Confirmed, h.FromStatus);
            Assert.Equal(RegistrationStatus.Absent, h.ToStatus);
            Assert.Equal(OrganiserId, h.ChangedById);
            Assert.Equal("Tự chốt điểm danh khi hoàn tất sự kiện", h.Note);
        });
        var eventHistory = await Service(Organiser).GetStatusHistoryAsync(closed.Id, CancellationToken.None);
        Assert.Contains("3 lượt", eventHistory[0].Note);
    }

    [Fact]
    public async Task ChangeStatusAsync_CompletedWithConfirmedAndNote_AppendsAutoNoteWithinLimit()
    {
        var closed = SeedEvent(EventStatus.RegistrationClosed, sessions: 1);
        SeedRegistrations(closed.Sessions.First(), RegistrationStatus.Confirmed, 1);
        _time.Now = closed.EndAt;

        await Service(Organiser).ChangeStatusAsync(closed.Id, To(EventStatus.Completed, new string('x', 500)), CancellationToken.None);

        var eventHistory = await Service(Organiser).GetStatusHistoryAsync(closed.Id, CancellationToken.None);
        Assert.Equal(500, eventHistory[0].Note!.Length);
        Assert.EndsWith("1 lượt chưa check-in chuyển thành Vắng.)", eventHistory[0].Note);
    }

    [Fact]
    public async Task ChangeStatusAsync_CompletedWithoutConfirmed_KeepsNote()
    {
        var closed = SeedEvent(EventStatus.RegistrationClosed, sessions: 1);
        SeedRegistrations(closed.Sessions.First(), RegistrationStatus.Attended, 1);
        SeedRegistrations(closed.Sessions.First(), RegistrationStatus.Waitlisted, 1);
        _time.Now = closed.EndAt;

        await Service(Organiser).ChangeStatusAsync(closed.Id, To(EventStatus.Completed, "Xong"), CancellationToken.None);

        var eventHistory = await Service(Organiser).GetStatusHistoryAsync(closed.Id, CancellationToken.None);
        Assert.Equal("Xong", eventHistory[0].Note);
        Assert.Empty(await _db.RegistrationStatusHistory.ToListAsync());
        Assert.Equal(1, await _db.Registrations.CountAsync(r => r.Status == RegistrationStatus.Waitlisted));
    }

    [Fact]
    public async Task ChangeStatusAsync_CancelWithoutNote_ThrowsValidationFailed()
    {
        var published = SeedEvent(EventStatus.Published, sessions: 1);

        await AssertAppExceptionAsync(ErrorCodes.ValidationFailed,
            () => Service(Organiser).ChangeStatusAsync(published.Id, To(EventStatus.Cancelled, "  "), CancellationToken.None));
    }

    [Fact]
    public async Task ChangeStatusAsync_CancelPublishedWith10Confirmed3Waitlisted_CancelsAll13WithHistory()
    {
        var published = SeedEvent(EventStatus.Published, sessions: 2);
        var sessions = published.Sessions.ToList();
        SeedRegistrations(sessions[0], RegistrationStatus.Confirmed, 10);
        SeedRegistrations(sessions[1], RegistrationStatus.Waitlisted, 3);
        SeedRegistrations(sessions[1], RegistrationStatus.Cancelled, 1);

        await Service(Organiser).ChangeStatusAsync(published.Id, To(EventStatus.Cancelled, "Mưa bão"), CancellationToken.None);

        Assert.Equal(14, await _db.Registrations.CountAsync(r => r.Status == RegistrationStatus.Cancelled));
        var history = await _db.RegistrationStatusHistory.ToListAsync();
        Assert.Equal(13, history.Count);
        Assert.All(history, h =>
        {
            Assert.Equal(RegistrationStatus.Cancelled, h.ToStatus);
            Assert.Equal(OrganiserId, h.ChangedById);
            Assert.Equal("Sự kiện bị hủy", h.Note);
        });
        var eventHistory = await Service(Organiser).GetStatusHistoryAsync(published.Id, CancellationToken.None);
        Assert.Equal("Mưa bão", eventHistory[0].Note);
    }

    private static ChangeEventStatusRequest To(EventStatus status, string? note = null) =>
        new() { ToStatus = status, Note = note };

    private static UpdateEventRequest UpdateFrom(Event source, string? name = null) => new()
    {
        Name = name ?? source.Name,
        CategoryId = source.CategoryId,
        StartAt = source.StartAt,
        EndAt = source.EndAt,
        RegistrationDeadline = source.RegistrationDeadline,
    };

    [Fact]
    public async Task GetStatusHistoryAsync_OtherOrganisersEvent_ThrowsForbidden()
    {
        var other = SeedEvent(EventStatus.Draft, OtherOrganiserId);

        await AssertAppExceptionAsync(ErrorCodes.Forbidden,
            () => Service(Organiser).GetStatusHistoryAsync(other.Id, CancellationToken.None));
    }

    [Fact]
    public async Task ListAsync_AdminFiltersByOrganiser_ReturnsThatOrganisersEvents()
    {
        SeedEvent(EventStatus.Draft);
        var other = SeedEvent(EventStatus.Draft, OtherOrganiserId);

        var result = await Service(Admin).ListAsync(new EventQuery { OrganiserId = OtherOrganiserId }, CancellationToken.None);

        Assert.Equal(other.Id, Assert.Single(result.Items).Id);
    }

    [Fact]
    public async Task GetAsync_OwnDraft_ReturnsDetailWithSessions()
    {
        var draft = SeedEvent(EventStatus.Draft, sessions: 2);

        var detail = await Service(Organiser).GetAsync(draft.Id, CancellationToken.None);

        Assert.Equal(OrganiserId, detail.Organiser.Id);
        Assert.Equal(["Phiên 1", "Phiên 2"], detail.Sessions.Select(s => s.Title));
    }

    [Fact]
    public async Task ChangeStatusAsync_DeadlinePassed_ThrowsInvalidState()
    {
        var draft = SeedEvent(EventStatus.Draft, sessions: 1);
        _time.Now = draft.RegistrationDeadline;

        await AssertAppExceptionAsync(ErrorCodes.InvalidState,
            () => Service(Organiser).ChangeStatusAsync(draft.Id, To(EventStatus.Published), CancellationToken.None));
    }
}
