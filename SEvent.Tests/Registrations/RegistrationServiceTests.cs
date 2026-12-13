using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using SEvent.Common.Codes;
using SEvent.Common.Errors;
using SEvent.Dtos.Registrations;
using SEvent.Entities;
using SEvent.Models;
using SEvent.Repositories.Registrations;
using SEvent.Services.Registrations;
using SEvent.Tests.Infrastructure;

namespace SEvent.Tests.Registrations;

/// <summary>Tiêu chí chấp nhận của FR-PA-04..06, FR-OR-06..08, FR-ST-02, FR-SP-02 và BR-22…BR-27.</summary>
public sealed class RegistrationServiceTests : IDisposable
{
    private const int AdminId = 1;
    private const int OrganiserId = 2;
    private const int OtherOrganiserId = 3;
    private const int StaffId = 4;
    private const int SpeakerId = 5;

    private static readonly DateTimeOffset Now = new(2026, 12, 10, 1, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Start = new(2026, 12, 20, 1, 0, 0, TimeSpan.Zero);

    private readonly AppDbContext _db;
    private readonly FixedTimeProvider _time = new(Now);
    private readonly Venue _venue = new() { Name = "Hội trường A", Address = "A", Capacity = 200 };
    private readonly Category _category = new() { Name = "Hội thảo" };
    private readonly Event _event;
    private readonly Session _session;
    private int _nextParticipantId = 100;

    public RegistrationServiceTests()
    {
        _db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options);
        _db.Users.AddRange(
            NewUser(AdminId, Role.Admin),
            NewUser(OrganiserId, Role.Organiser),
            NewUser(OtherOrganiserId, Role.Organiser),
            NewUser(StaffId, Role.Staff),
            NewUser(SpeakerId, Role.Speaker));
        _event = NewEvent("Workshop AI", EventStatus.Published);
        _session = NewSession(_event, "Phiên sáng", Start, Start.AddHours(2), capacity: 2);
        _db.EventStaff.Add(new EventStaff { Event = _event, UserId = StaffId });
        _db.SaveChanges();
    }

    public void Dispose() => _db.Dispose();

    private static FakeCurrentUser Organiser => new(OrganiserId, Role.Organiser);

    private static FakeCurrentUser Participant(int id) => new(id, Role.Participant);

    private static User NewUser(int id, Role role)
    {
        var user = new User { Id = id, Email = $"u{id}@example.com", FullName = $"User {id}", PasswordHash = "x" };
        user.Roles.Add(new UserRole { UserId = id, Role = role });
        return user;
    }

    private Event NewEvent(string name, EventStatus status)
    {
        var ev = new Event
        {
            Name = name,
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

    private Session NewSession(Event ev, string title, DateTimeOffset startAt, DateTimeOffset endAt, int capacity)
    {
        var session = new Session { Title = title, Event = ev, Venue = _venue, StartAt = startAt, EndAt = endAt, Capacity = capacity };
        _db.Sessions.Add(session);
        return session;
    }

    private int NewParticipant()
    {
        var id = _nextParticipantId++;
        _db.Users.Add(NewUser(id, Role.Participant));
        _db.SaveChanges();
        return id;
    }

    private RegistrationService Service(FakeCurrentUser user) => new(new RegistrationRepository(_db), user, _time);

    /// <summary>Đăng ký bằng service, đồng hồ tiến 1 phút để thứ tự <c>registered_at</c> rõ ràng.</summary>
    private async Task<RegistrationResultDto> RegisterAsync(int participantId, Session? session = null)
    {
        _time.Now = _time.Now.AddMinutes(1);
        return await Service(Participant(participantId)).RegisterAsync((session ?? _session).Id, CancellationToken.None);
    }

    private Task<RegistrationResultDto> CancelAsync(int participantId, int registrationId) =>
        Service(Participant(participantId)).CancelAsync(registrationId, CancellationToken.None);

    private static async Task AssertAppExceptionAsync(string code, Func<Task> action)
    {
        var ex = await Assert.ThrowsAsync<AppException>(action);
        Assert.Equal(code, ex.Code);
    }

    [Fact]
    public async Task RegisterAsync_CapacityTwoWithOneConfirmed_SecondConfirmedThenThirdWaitlistedFirst()
    {
        await RegisterAsync(NewParticipant());

        var second = await RegisterAsync(NewParticipant());
        var third = await RegisterAsync(NewParticipant());

        Assert.Equal(RegistrationStatus.Confirmed, second.Status);
        Assert.Null(second.WaitlistPosition);
        Assert.Equal(RegistrationStatus.Waitlisted, third.Status);
        Assert.Equal(1, third.WaitlistPosition);
    }

    [Fact]
    public async Task RegisterAsync_LastSeat_NextPersonWaitlistedFirst()
    {
        var oneSeat = NewSession(_event, "Phiên 1 chỗ", Start.AddHours(3), Start.AddHours(4), capacity: 1);
        _db.SaveChanges();

        var first = await RegisterAsync(NewParticipant(), oneSeat);
        var second = await RegisterAsync(NewParticipant(), oneSeat);

        Assert.Equal(RegistrationStatus.Confirmed, first.Status);
        Assert.Equal(RegistrationStatus.Waitlisted, second.Status);
        Assert.Equal(1, second.WaitlistPosition);
    }

    [Fact]
    public async Task RegisterAsync_NewRegistration_HasCodeSourceAndHistory()
    {
        var participant = NewParticipant();

        var result = await RegisterAsync(participant);

        // BR-26
        Assert.Equal(CodeGenerator.Length, result.Code.Length);
        Assert.All(result.Code, c => Assert.Contains(c, CodeGenerator.Alphabet));
        var saved = await _db.Registrations.Include(r => r.StatusHistory).SingleAsync(r => r.Id == result.Id);
        Assert.Equal(RegistrationSource.Web, saved.Source);
        // BR-27: null → Confirmed, người đổi là người đăng ký
        var history = Assert.Single(saved.StatusHistory);
        Assert.Null(history.FromStatus);
        Assert.Equal(RegistrationStatus.Confirmed, history.ToStatus);
        Assert.Equal(participant, history.ChangedById);
    }

    [Fact]
    public async Task RegisterAsync_OverlappingSessionOfOtherEvent_ThrowsScheduleConflict()
    {
        // 08:00–10:00 và 09:00–11:00 giờ VN
        var morning = new DateTimeOffset(2026, 12, 20, 8, 0, 0, TimeSpan.FromHours(7));
        var first = NewSession(_event, "Phiên 8h", morning, morning.AddHours(2), capacity: 10);
        var other = NewSession(NewEvent("Hội thảo khác", EventStatus.Published), "Phiên 9h", morning.AddHours(1), morning.AddHours(3), capacity: 10);
        _db.SaveChanges();
        var participant = NewParticipant();
        await RegisterAsync(participant, first);

        var ex = await Assert.ThrowsAsync<AppException>(() => RegisterAsync(participant, other));

        Assert.Equal(ErrorCodes.ScheduleConflict, ex.Code);
        Assert.Contains("Phiên 8h", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task RegisterAsync_AdjacentSession_Succeeds()
    {
        var next = NewSession(_event, "Phiên kế", Start.AddHours(2), Start.AddHours(3), capacity: 10);
        _db.SaveChanges();
        var participant = NewParticipant();
        await RegisterAsync(participant);

        var result = await RegisterAsync(participant, next);

        Assert.Equal(RegistrationStatus.Confirmed, result.Status);
    }

    [Fact]
    public async Task RegisterAsync_AlreadyRegistered_ThrowsAlreadyRegistered()
    {
        var participant = NewParticipant();
        await RegisterAsync(participant);

        await AssertAppExceptionAsync(ErrorCodes.AlreadyRegistered, () => RegisterAsync(participant));
    }

    [Fact]
    public async Task RegisterAsync_AfterCancelWhenFull_CreatesNewRegistrationAtEndOfWaitlist()
    {
        var participant = NewParticipant();
        var old = await RegisterAsync(participant);
        await RegisterAsync(NewParticipant());
        await CancelAsync(participant, old.Id);
        await RegisterAsync(NewParticipant());
        await RegisterAsync(NewParticipant());

        var again = await RegisterAsync(participant);

        Assert.NotEqual(old.Id, again.Id);
        Assert.Equal(RegistrationStatus.Waitlisted, again.Status);
        Assert.Equal(2, again.WaitlistPosition);
    }

    [Theory]
    [InlineData(EventStatus.Draft)]
    [InlineData(EventStatus.RegistrationClosed)]
    [InlineData(EventStatus.Cancelled)]
    public async Task RegisterAsync_EventNotPublished_ThrowsRegistrationClosed(EventStatus status)
    {
        _event.Status = status;
        _db.SaveChanges();

        await AssertAppExceptionAsync(ErrorCodes.RegistrationClosed, () => RegisterAsync(NewParticipant()));
    }

    [Fact]
    public async Task RegisterAsync_AtDeadline_ThrowsRegistrationClosed()
    {
        _time.Now = _event.RegistrationDeadline.AddMinutes(-1);

        await AssertAppExceptionAsync(ErrorCodes.RegistrationClosed, () => RegisterAsync(NewParticipant()));
    }

    [Fact]
    public async Task RegisterAsync_UnknownSession_ThrowsNotFound()
    {
        await AssertAppExceptionAsync(
            ErrorCodes.NotFound, () => Service(Participant(NewParticipant())).RegisterAsync(9999, CancellationToken.None));
    }

    [Fact]
    public async Task CancelAsync_ConfirmedWithWaitlist_PromotesFirstWaitingBySystem()
    {
        var p1 = NewParticipant();
        var r1 = await RegisterAsync(p1);
        await RegisterAsync(NewParticipant());
        var r3 = await RegisterAsync(NewParticipant());
        var r4 = await RegisterAsync(NewParticipant());

        var cancelled = await CancelAsync(p1, r1.Id);

        Assert.Equal(RegistrationStatus.Cancelled, cancelled.Status);
        var promoted = await _db.Registrations.Include(r => r.StatusHistory).SingleAsync(r => r.Id == r3.Id);
        Assert.Equal(RegistrationStatus.Confirmed, promoted.Status);
        // BR-23: người đổi = hệ thống
        var row = Assert.Single(promoted.StatusHistory, h => h.ToStatus == RegistrationStatus.Confirmed);
        Assert.Equal(RegistrationStatus.Waitlisted, row.FromStatus);
        Assert.Null(row.ChangedById);
        Assert.Equal(RegistrationService.PromotedNote, row.Note);
        Assert.Equal(RegistrationStatus.Waitlisted, (await _db.Registrations.FindAsync(r4.Id))!.Status);
    }

    [Fact]
    public async Task CancelAsync_Waitlisted_NoPromotionAndNextPositionDecreases()
    {
        await RegisterAsync(NewParticipant());
        await RegisterAsync(NewParticipant());
        var p3 = NewParticipant();
        var r3 = await RegisterAsync(p3);
        var r4 = await RegisterAsync(NewParticipant());
        Assert.Equal(2, r4.WaitlistPosition);

        await CancelAsync(p3, r3.Id);

        var waitlist = await Service(Organiser).ListWaitlistAsync(_session.Id, CancellationToken.None);
        var only = Assert.Single(waitlist);
        Assert.Equal(r4.Id, only.Id);
        Assert.Equal(1, only.Position);
        Assert.Equal(2, await _db.Registrations.CountAsync(r => r.Status == RegistrationStatus.Confirmed));
    }

    [Fact]
    public async Task CancelAsync_SessionStarted_ThrowsInvalidState()
    {
        var participant = NewParticipant();
        var result = await RegisterAsync(participant);
        _time.Now = Start;

        await AssertAppExceptionAsync(ErrorCodes.InvalidState, () => CancelAsync(participant, result.Id));
    }

    [Fact]
    public async Task CancelAsync_AlreadyCancelled_ThrowsInvalidState()
    {
        var participant = NewParticipant();
        var result = await RegisterAsync(participant);
        await CancelAsync(participant, result.Id);

        await AssertAppExceptionAsync(ErrorCodes.InvalidState, () => CancelAsync(participant, result.Id));
    }

    [Fact]
    public async Task CancelAsync_OtherParticipant_ThrowsForbidden()
    {
        var result = await RegisterAsync(NewParticipant());

        await AssertAppExceptionAsync(ErrorCodes.Forbidden, () => CancelAsync(NewParticipant(), result.Id));
    }

    [Fact]
    public async Task ListMineAsync_EventCancelled_StillShowsCancelledRegistration()
    {
        var participant = NewParticipant();
        var result = await RegisterAsync(participant);
        var saved = await _db.Registrations.FindAsync(result.Id);
        saved!.Status = RegistrationStatus.Cancelled;
        _event.Status = EventStatus.Cancelled;
        _db.SaveChanges();

        var mine = await Service(Participant(participant)).ListMineAsync(new MyRegistrationQuery(), CancellationToken.None);

        var item = Assert.Single(mine.Items);
        Assert.Equal(RegistrationStatus.Cancelled, item.Status);
        Assert.Equal(EventStatus.Cancelled, item.EventStatus);
        Assert.False(item.CanCancel);
    }

    [Fact]
    public async Task ListMineAsync_Waitlisted_ShowsPositionAndCanCancel()
    {
        await RegisterAsync(NewParticipant());
        await RegisterAsync(NewParticipant());
        var participant = NewParticipant();
        await RegisterAsync(participant);

        var mine = await Service(Participant(participant)).ListMineAsync(new MyRegistrationQuery(), CancellationToken.None);

        var item = Assert.Single(mine.Items);
        Assert.Equal(1, item.WaitlistPosition);
        Assert.True(item.CanCancel);
        Assert.False(item.CanFeedback);
        Assert.Equal("Hội trường A", item.VenueName);
    }

    [Fact]
    public async Task ListBySessionAsync_SearchCodePrefix_FindsRegistration()
    {
        var result = await RegisterAsync(NewParticipant());
        await RegisterAsync(NewParticipant());
        var saved = await _db.Registrations.FindAsync(result.Id);
        saved!.Code = "K7M2QX9A";
        _db.SaveChanges();

        var page = await Service(Organiser).ListBySessionAsync(
            _session.Id, new SessionRegistrationQuery { Q = "K7M2" }, CancellationToken.None);

        var item = Assert.Single(page.Items);
        Assert.Equal("K7M2QX9A", item.Code);
    }

    [Fact]
    public async Task ListBySessionAsync_FilterWaitlisted_EachRowHasPosition()
    {
        for (var i = 0; i < 4; i++)
        {
            await RegisterAsync(NewParticipant());
        }

        var page = await Service(Organiser).ListBySessionAsync(
            _session.Id, new SessionRegistrationQuery { Status = RegistrationStatus.Waitlisted }, CancellationToken.None);

        Assert.Equal([1, 2], page.Items.Select(i => i.WaitlistPosition));
    }

    [Fact]
    public async Task ListBySessionAsync_AssignedStaff_DefaultHidesWaitlisted()
    {
        for (var i = 0; i < 3; i++)
        {
            await RegisterAsync(NewParticipant());
        }

        var page = await Service(new FakeCurrentUser(StaffId, Role.Staff)).ListBySessionAsync(
            _session.Id, new SessionRegistrationQuery(), CancellationToken.None);

        Assert.Equal(2, page.TotalCount);
        Assert.DoesNotContain(page.Items, i => i.Status == RegistrationStatus.Waitlisted);
    }

    [Fact]
    public async Task ListBySessionAsync_AssignedSpeaker_SeesAll()
    {
        _db.SessionSpeakers.Add(new SessionSpeaker { SessionId = _session.Id, UserId = SpeakerId });
        _db.SaveChanges();
        for (var i = 0; i < 3; i++)
        {
            await RegisterAsync(NewParticipant());
        }

        var page = await Service(new FakeCurrentUser(SpeakerId, Role.Speaker)).ListBySessionAsync(
            _session.Id, new SessionRegistrationQuery(), CancellationToken.None);

        Assert.Equal(3, page.TotalCount);
    }

    [Fact]
    public async Task ListBySessionAsync_SpeakerNotAssigned_ThrowsForbidden()
    {
        await AssertAppExceptionAsync(ErrorCodes.Forbidden, () => Service(new FakeCurrentUser(SpeakerId, Role.Speaker))
            .ListBySessionAsync(_session.Id, new SessionRegistrationQuery(), CancellationToken.None));
    }

    [Fact]
    public async Task ListBySessionAsync_OtherOrganiser_ThrowsForbidden()
    {
        await AssertAppExceptionAsync(ErrorCodes.Forbidden, () => Service(new FakeCurrentUser(OtherOrganiserId, Role.Organiser))
            .ListBySessionAsync(_session.Id, new SessionRegistrationQuery(), CancellationToken.None));
    }

    [Fact]
    public async Task ListBySessionAsync_UnknownSort_ThrowsValidationFailed()
    {
        await AssertAppExceptionAsync(ErrorCodes.ValidationFailed, () => Service(Organiser)
            .ListBySessionAsync(_session.Id, new SessionRegistrationQuery { Sort = "email" }, CancellationToken.None));
    }

    [Fact]
    public async Task GetAsync_PromotedRegistration_HistoryNewestFirstWithSystemRow()
    {
        var p1 = NewParticipant();
        var r1 = await RegisterAsync(p1);
        await RegisterAsync(NewParticipant());
        var p3 = NewParticipant();
        var r3 = await RegisterAsync(p3);
        _time.Now = _time.Now.AddMinutes(1);
        await CancelAsync(p1, r1.Id);

        var detail = await Service(Participant(p3)).GetAsync(r3.Id, CancellationToken.None);

        Assert.Equal(RegistrationStatus.Confirmed, detail.Status);
        Assert.Equal(2, detail.History.Count);
        var newest = detail.History[0];
        Assert.Equal(RegistrationStatus.Waitlisted, newest.FromStatus);
        Assert.Equal(RegistrationStatus.Confirmed, newest.ToStatus);
        Assert.Null(newest.ChangedById);
        Assert.Equal(RegistrationService.PromotedNote, newest.Note);
    }

    [Fact]
    public async Task GetAsync_OtherParticipant_ThrowsForbidden()
    {
        var result = await RegisterAsync(NewParticipant());

        await AssertAppExceptionAsync(
            ErrorCodes.Forbidden, () => Service(Participant(NewParticipant())).GetAsync(result.Id, CancellationToken.None));
    }

    [Fact]
    public async Task GetAsync_AssignedStaff_ReturnsDetail()
    {
        var result = await RegisterAsync(NewParticipant());

        var detail = await Service(new FakeCurrentUser(StaffId, Role.Staff)).GetAsync(result.Id, CancellationToken.None);

        Assert.Equal(result.Code, detail.Code);
        Assert.Equal(_event.Name, detail.Event.Name);
    }

    [Fact]
    public async Task GetAsync_UnknownRegistration_ThrowsNotFound()
    {
        await AssertAppExceptionAsync(ErrorCodes.NotFound, () => Service(Organiser).GetAsync(9999, CancellationToken.None));
    }

    [Fact]
    public async Task ListWaitlistAsync_FirstPromoted_OthersMoveUp()
    {
        var p1 = NewParticipant();
        var r1 = await RegisterAsync(p1);
        await RegisterAsync(NewParticipant());
        await RegisterAsync(NewParticipant());
        var r4 = await RegisterAsync(NewParticipant());
        var r5 = await RegisterAsync(NewParticipant());

        await CancelAsync(p1, r1.Id);

        var waitlist = await Service(Organiser).ListWaitlistAsync(_session.Id, CancellationToken.None);
        Assert.Equal([(1, r4.Id), (2, r5.Id)], waitlist.Select(w => (w.Position, w.Id)));
    }

    [Fact]
    public async Task ListWaitlistAsync_OtherOrganiser_ThrowsForbidden()
    {
        await AssertAppExceptionAsync(ErrorCodes.Forbidden, () => Service(new FakeCurrentUser(OtherOrganiserId, Role.Organiser))
            .ListWaitlistAsync(_session.Id, CancellationToken.None));
    }
}
