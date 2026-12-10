using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SEvent.Entities;
using SEvent.Models;
using SEvent.Tests.Infrastructure;

namespace SEvent.Tests.Attendance;

/// <summary>API InMemory với đồng hồ cố định cho các BR điểm danh phụ thuộc thời gian.</summary>
public sealed class AttendanceApiFactory : InMemoryApiFactory
{
    public FixedTimeProvider Clock { get; } = new(new DateTimeOffset(2026, 12, 20, 0, 0, 0, TimeSpan.Zero));

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<TimeProvider>();
            services.AddSingleton<TimeProvider>(Clock);
        });
    }
}

/// <summary>Tiêu chí chấp nhận của FR-ST-01, FR-ST-03, FR-ST-04, FR-ST-05 và BR-04, BR-27…30.</summary>
public class AttendanceApiTests(AttendanceApiFactory factory) : IClassFixture<AttendanceApiFactory>
{
    // Phiên mẫu bắt đầu 08:00 giờ VN (01:00 UTC), dài 2 giờ
    private static readonly DateTimeOffset Start = new(2026, 12, 20, 1, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task CheckIn_At0729ForStart0800_Returns422_At0730_Succeeds()
    {
        var s = await AddSessionAsync();
        var r = await AddRegistrationAsync(s.SessionId, RegistrationStatus.Confirmed);

        factory.Clock.Now = Start.AddMinutes(-31);
        var early = await CheckIn(s, r.Code);
        factory.Clock.Now = Start.AddMinutes(-30);
        var onTime = await CheckIn(s, r.Code);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, early.StatusCode);
        Assert.Equal("CHECKIN_NOT_ALLOWED", (await ReadJsonAsync(early)).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.OK, onTime.StatusCode);
        var body = await ReadJsonAsync(onTime);
        Assert.Equal("Attended", body.GetProperty("status").GetString());
        Assert.False(body.GetProperty("alreadyCheckedIn").GetBoolean());
        Assert.Equal(Start.AddMinutes(-30), body.GetProperty("checkInAt").GetDateTimeOffset());

        var history = await HistoryAsync(r.Id);
        var last = history[^1];
        Assert.Equal((RegistrationStatus.Confirmed, RegistrationStatus.Attended, s.StaffId), (last.FromStatus, last.ToStatus, last.ChangedById));
    }

    [Fact]
    public async Task CheckIn_AfterEnd_Returns422()
    {
        var s = await AddSessionAsync();
        var r = await AddRegistrationAsync(s.SessionId, RegistrationStatus.Confirmed);
        factory.Clock.Now = Start.AddHours(2).AddSeconds(1);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await CheckIn(s, r.Code)).StatusCode);
    }

    [Fact]
    public async Task CheckIn_ByEmailCaseInsensitive_Succeeds()
    {
        var s = await AddSessionAsync();
        var r = await AddRegistrationAsync(s.SessionId, RegistrationStatus.Confirmed);
        factory.Clock.Now = Start;

        var response = await CheckIn(s, r.Email.ToUpperInvariant());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(r.Id, (await ReadJsonAsync(response)).GetProperty("registrationId").GetInt32());
    }

    [Fact]
    public async Task CheckIn_CodeOfAnotherSession_Returns404()
    {
        var s = await AddSessionAsync();
        var other = await AddSessionAsync();
        var r = await AddRegistrationAsync(other.SessionId, RegistrationStatus.Confirmed);
        factory.Clock.Now = Start;

        Assert.Equal(HttpStatusCode.NotFound, (await CheckIn(s, r.Code)).StatusCode);
    }

    [Fact]
    public async Task CheckIn_AlreadyAttended_ReturnsOldTimeWithoutNewHistory()
    {
        var s = await AddSessionAsync();
        var r = await AddRegistrationAsync(s.SessionId, RegistrationStatus.Confirmed);
        factory.Clock.Now = Start;
        await CheckIn(s, r.Code);
        var before = (await HistoryAsync(r.Id)).Count;

        factory.Clock.Now = Start.AddMinutes(20);
        var again = await CheckIn(s, r.Code);

        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        var body = await ReadJsonAsync(again);
        Assert.True(body.GetProperty("alreadyCheckedIn").GetBoolean());
        Assert.Equal(Start, body.GetProperty("checkInAt").GetDateTimeOffset());
        Assert.Equal(before, (await HistoryAsync(r.Id)).Count);
    }

    [Fact]
    public async Task CheckIn_OwnRegistration_Returns422()
    {
        var s = await AddSessionAsync();
        var own = await AddRegistrationAsync(s.SessionId, RegistrationStatus.Confirmed, participantId: s.StaffId);
        factory.Clock.Now = Start;

        var response = await CheckIn(s, own.Code);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
    }

    [Theory]
    [InlineData(RegistrationStatus.Waitlisted)]
    [InlineData(RegistrationStatus.Cancelled)]
    public async Task CheckIn_WaitlistedOrCancelled_Returns422(RegistrationStatus status)
    {
        var s = await AddSessionAsync();
        var r = await AddRegistrationAsync(s.SessionId, status);
        factory.Clock.Now = Start;

        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await CheckIn(s, r.Code)).StatusCode);
    }

    [Fact]
    public async Task CheckIn_AbsentWithoutNote_Returns400_WithNote_Attended()
    {
        var s = await AddSessionAsync();
        var r = await AddRegistrationAsync(s.SessionId, RegistrationStatus.Absent);
        factory.Clock.Now = Start.AddHours(5);

        var withoutNote = await CheckIn(s, r.Code);
        var withNote = await CheckIn(s, r.Code, "Đến muộn, quên quét mã");

        Assert.Equal(HttpStatusCode.BadRequest, withoutNote.StatusCode);
        Assert.True((await ReadJsonAsync(withoutNote)).GetProperty("errors").TryGetProperty("note", out _));
        Assert.Equal(HttpStatusCode.OK, withNote.StatusCode);
        var last = (await HistoryAsync(r.Id))[^1];
        Assert.Equal((RegistrationStatus.Absent, RegistrationStatus.Attended, "Đến muộn, quên quét mã"), (last.FromStatus, last.ToStatus, last.Note));
    }

    [Fact]
    public async Task CheckIn_AbsentInCompletedEvent_Returns422()
    {
        var s = await AddSessionAsync(EventStatus.Completed);
        var r = await AddRegistrationAsync(s.SessionId, RegistrationStatus.Absent);
        factory.Clock.Now = Start.AddDays(1);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await CheckIn(s, r.Code, "Sửa nhầm")).StatusCode);
    }

    [Fact]
    public async Task CheckIn_StaffOfAnotherEvent_Returns403()
    {
        var s = await AddSessionAsync();
        var other = await AddSessionAsync();
        var r = await AddRegistrationAsync(s.SessionId, RegistrationStatus.Confirmed);
        factory.Clock.Now = Start;

        var response = await As(other.StaffId, Role.Staff)
            .PostAsJsonAsync($"/api/sessions/{s.SessionId}/attendance/check-in", new { keyword = r.Code });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task CheckIn_Admin_Returns403()
    {
        var s = await AddSessionAsync();
        factory.Clock.Now = Start;

        var response = await As(1, Role.Admin).PostAsJsonAsync($"/api/sessions/{s.SessionId}/attendance/check-in", new { keyword = "ABCDEFGH" });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Finalize_SevenConfirmed_MarksSevenThenZero()
    {
        var s = await AddSessionAsync();
        for (var i = 0; i < 9; i++)
        {
            await AddRegistrationAsync(s.SessionId, RegistrationStatus.Attended);
        }

        for (var i = 0; i < 7; i++)
        {
            await AddRegistrationAsync(s.SessionId, RegistrationStatus.Confirmed);
        }

        factory.Clock.Now = Start.AddHours(2);
        var first = await Finalize(s);
        var second = await Finalize(s);

        Assert.Equal(7, (await ReadJsonAsync(first)).GetProperty("markedAbsent").GetInt32());
        Assert.Equal(0, (await ReadJsonAsync(second)).GetProperty("markedAbsent").GetInt32());
        var summary = await ReadJsonAsync(await As(s.StaffId, Role.Staff).GetAsync($"/api/sessions/{s.SessionId}/attendance/summary"));
        Assert.Equal(7, summary.GetProperty("absent").GetInt32());
        Assert.Equal(0, summary.GetProperty("confirmed").GetInt32());
    }

    [Fact]
    public async Task Finalize_BeforeEnd_Returns422InvalidState()
    {
        var s = await AddSessionAsync();
        factory.Clock.Now = Start.AddHours(2).AddSeconds(-1);

        var response = await Finalize(s);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("INVALID_STATE", (await ReadJsonAsync(response)).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Finalize_CompletedEvent_Returns422InvalidState()
    {
        // BR-30: sự kiện Completed thì dữ liệu điểm danh bị khóa
        var s = await AddSessionAsync(EventStatus.Completed);
        await AddRegistrationAsync(s.SessionId, RegistrationStatus.Confirmed);
        factory.Clock.Now = Start.AddDays(1);

        var response = await Finalize(s);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("INVALID_STATE", (await ReadJsonAsync(response)).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Summary_90AttendedAnd7Absent_Rate09278()
    {
        var s = await AddSessionAsync(capacity: 120);
        await AddRegistrationsAsync(s.SessionId, RegistrationStatus.Attended, 90);
        await AddRegistrationsAsync(s.SessionId, RegistrationStatus.Absent, 7);
        await AddRegistrationsAsync(s.SessionId, RegistrationStatus.Waitlisted, 2);

        var body = await ReadJsonAsync(await As(s.OrganiserId, Role.Organiser).GetAsync($"/api/sessions/{s.SessionId}/attendance/summary"));

        Assert.Equal(0.9278m, body.GetProperty("attendanceRate").GetDecimal());
        Assert.Equal(120, body.GetProperty("capacity").GetInt32());
        Assert.Equal(2, body.GetProperty("waitlisted").GetInt32());
    }

    [Fact]
    public async Task Summary_NoAttendedOrAbsent_RateNull()
    {
        var s = await AddSessionAsync();
        await AddRegistrationAsync(s.SessionId, RegistrationStatus.Confirmed);

        var body = await ReadJsonAsync(await As(s.StaffId, Role.Staff).GetAsync($"/api/sessions/{s.SessionId}/attendance/summary"));

        Assert.Equal(JsonValueKind.Null, body.GetProperty("attendanceRate").ValueKind);
    }

    [Fact]
    public async Task Summary_Permissions_OwnersAllowedOthersForbidden()
    {
        var s = await AddSessionAsync();
        var other = await AddSessionAsync();
        var url = $"/api/sessions/{s.SessionId}/attendance/summary";

        Assert.Equal(HttpStatusCode.OK, (await As(s.SpeakerId, Role.Speaker).GetAsync(url)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await As(1, Role.Admin).GetAsync(url)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await As(other.OrganiserId, Role.Organiser).GetAsync(url)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await As(other.SpeakerId, Role.Speaker).GetAsync(url)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await As(other.StaffId, Role.Staff).GetAsync(url)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await As(1, Role.Admin).GetAsync("/api/sessions/999999/attendance/summary")).StatusCode);
    }

    [Fact]
    public async Task MyStaffSessions_OngoingThenUpcomingThenPast()
    {
        var staffId = await AddUserAsync();
        factory.Clock.Now = new DateTimeOffset(2026, 12, 21, 3, 0, 0, TimeSpan.Zero);
        var now = factory.Clock.Now;
        var past = await AddSessionAsync(staffId: staffId, start: now.AddDays(-1));
        var ongoing = await AddSessionAsync(staffId: staffId, start: now.AddMinutes(-30));
        var upcoming = await AddSessionAsync(staffId: staffId, start: now.AddDays(1));

        var body = await ReadJsonAsync(await As(staffId, Role.Staff).GetAsync("/api/me/staff-sessions"));

        var ids = body.EnumerateArray().Select(x => x.GetProperty("sessionId").GetInt32()).ToList();
        Assert.Equal([ongoing.SessionId, upcoming.SessionId, past.SessionId], ids);
    }

    [Fact]
    public async Task MyStaffSessions_RemovedFromEvent_NoLongerListed()
    {
        var staffId = await AddUserAsync();
        var s = await AddSessionAsync(staffId: staffId);
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.EventStaff.Remove(await db.EventStaff.SingleAsync(x => x.EventId == s.EventId && x.UserId == staffId));
            await db.SaveChangesAsync();
        }

        var body = await ReadJsonAsync(await As(staffId, Role.Staff).GetAsync("/api/me/staff-sessions"));

        Assert.Empty(body.EnumerateArray());
    }

    private sealed record SessionSetup(int SessionId, int EventId, int OrganiserId, int StaffId, int SpeakerId);

    private sealed record RegistrationSetup(int Id, string Code, string Email);

    private Task<HttpResponseMessage> CheckIn(SessionSetup s, string keyword, string? note = null) =>
        As(s.StaffId, Role.Staff).PostAsJsonAsync($"/api/sessions/{s.SessionId}/attendance/check-in", new { keyword, note });

    private Task<HttpResponseMessage> Finalize(SessionSetup s) =>
        As(s.StaffId, Role.Staff).PostAsync($"/api/sessions/{s.SessionId}/attendance/finalize", null);

    private HttpClient As(int userId, Role role)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TestTokens.Create(userId, role.ToString()));
        return client;
    }

    private async Task<int> AddUserAsync()
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var user = NewUser();
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return user.Id;
    }

    /// <summary>Sự kiện có 1 phiên, 1 Organiser, 1 Staff được gán và 1 Speaker của phiên.</summary>
    private async Task<SessionSetup> AddSessionAsync(
        EventStatus status = EventStatus.Published, int capacity = 50, int? staffId = null, DateTimeOffset? start = null)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var startAt = start ?? Start;
        var organiser = NewUser();
        var speaker = NewUser();
        var ev = new Event
        {
            Name = "Sự kiện thử",
            Category = new Category { Name = $"Loại {Guid.NewGuid():N}" },
            Organiser = organiser,
            StartAt = startAt,
            EndAt = startAt.AddHours(2),
            RegistrationDeadline = startAt.AddDays(-1),
            Status = status,
        };
        var session = new Session
        {
            Title = "Phiên 1",
            Venue = new Venue { Name = $"Hội trường {Guid.NewGuid():N}", Address = "Hà Nội", Capacity = 200 },
            StartAt = startAt,
            EndAt = startAt.AddHours(2),
            Capacity = capacity,
        };
        session.Speakers.Add(new SessionSpeaker { User = speaker });
        ev.Sessions.Add(session);
        var staff = staffId is null ? NewUser() : null;
        ev.Staff.Add(staff is null ? new EventStaff { UserId = staffId!.Value } : new EventStaff { User = staff });
        db.Events.Add(ev);
        await db.SaveChangesAsync();
        return new SessionSetup(session.Id, ev.Id, organiser.Id, staffId ?? staff!.Id, speaker.Id);
    }

    private async Task<RegistrationSetup> AddRegistrationAsync(int sessionId, RegistrationStatus status, int? participantId = null)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var registration = NewRegistration(sessionId, status);
        if (participantId is { } id)
        {
            registration.ParticipantId = id;
        }
        else
        {
            registration.Participant = NewUser();
        }

        db.Registrations.Add(registration);
        await db.SaveChangesAsync();
        var email = await db.Users.Where(u => u.Id == registration.ParticipantId).Select(u => u.Email).SingleAsync();
        return new RegistrationSetup(registration.Id, registration.Code, email);
    }

    private async Task AddRegistrationsAsync(int sessionId, RegistrationStatus status, int count)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        for (var i = 0; i < count; i++)
        {
            var registration = NewRegistration(sessionId, status);
            registration.Participant = NewUser();
            db.Registrations.Add(registration);
        }

        await db.SaveChangesAsync();
    }

    private static Registration NewRegistration(int sessionId, RegistrationStatus status) => new()
    {
        Code = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant(),
        SessionId = sessionId,
        Status = status,
        RegisteredAt = Start.AddDays(-3),
        UpdatedAt = Start.AddDays(-3),
    };

    private static User NewUser() => new()
    {
        Email = $"u.{Guid.NewGuid():N}@attendance.vn",
        PasswordHash = "x",
        FullName = "Người Dùng",
        CreatedAt = Start.AddDays(-10),
    };

    private async Task<List<RegistrationStatusHistory>> HistoryAsync(int registrationId)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        return await db.RegistrationStatusHistory.AsNoTracking()
            .Where(h => h.RegistrationId == registrationId).OrderBy(h => h.Id).ToListAsync();
    }

    private static async Task<JsonElement> ReadJsonAsync(HttpResponseMessage response) =>
        JsonElement.Parse(await response.Content.ReadAsStringAsync());
}
