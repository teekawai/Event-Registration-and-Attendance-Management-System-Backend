using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SEvent.Entities;
using SEvent.Models;
using SEvent.Tests.Infrastructure;

namespace SEvent.Tests.Staffing;

/// <summary>Tiêu chí chấp nhận của FR-OR-04, FR-OR-05, FR-SP-01 và BR-04, BR-07, BR-08.</summary>
public class StaffingApiTests(InMemoryApiFactory factory) : IClassFixture<InMemoryApiFactory>
{
    private const string Password = "matkhau123";

    [Fact]
    public async Task AssignStaff_ActivatedParticipant_AddsStaffRoleWithoutCode()
    {
        var (organiser, eventId, _) = await AddEventAsync();
        var participant = await factory.AddUserAsync(Unique("tham.du"), Password, Role.Participant);

        var response = await As(organiser, Role.Organiser).PostAsJsonAsync($"/api/events/{eventId}/staff", new { email = participant.Email });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await ReadJsonAsync(response);
        Assert.Equal(JsonValueKind.Null, body.GetProperty("activationCode").ValueKind);
        Assert.False(body.GetProperty("accountCreated").GetBoolean());
        var user = await factory.FindUserAsync(participant.Email);
        Assert.Equal([Role.Staff, Role.Participant], user!.Roles.Select(r => r.Role).Order());
    }

    [Fact]
    public async Task AssignStaff_AssignedByAnotherOrganiser_Succeeds()
    {
        // BR-07: Organiser nào cũng gán được bất kỳ tài khoản cá nhân nào
        var (organiserA, eventA, _) = await AddEventAsync();
        var (organiserB, eventB, _) = await AddEventAsync();
        var staff = await factory.AddUserAsync(Unique("staff"), Password, "Nhân Viên", Role.Participant, Role.Staff);

        var a = await As(organiserA, Role.Organiser).PostAsJsonAsync($"/api/events/{eventA}/staff", new { email = staff.Email });
        var b = await As(organiserB, Role.Organiser).PostAsJsonAsync($"/api/events/{eventB}/staff", new { email = staff.Email });

        Assert.Equal(HttpStatusCode.Created, a.StatusCode);
        Assert.Equal(HttpStatusCode.Created, b.StatusCode);
    }

    [Theory]
    [InlineData(Role.Organiser)]
    [InlineData(Role.Admin)]
    public async Task AssignStaff_AdminOrOrganiserEmail_Returns409(Role role)
    {
        var (organiser, eventId, _) = await AddEventAsync();
        var other = await factory.AddUserAsync(Unique("dac.quyen"), Password, role);

        var response = await As(organiser, Role.Organiser).PostAsJsonAsync($"/api/events/{eventId}/staff", new { email = other.Email });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task AssignStaff_AlreadyAssigned_Returns409()
    {
        var (organiser, eventId, _) = await AddEventAsync();
        var participant = await factory.AddUserAsync(Unique("trung"), Password, Role.Participant);
        var client = As(organiser, Role.Organiser);
        await client.PostAsJsonAsync($"/api/events/{eventId}/staff", new { email = participant.Email });

        var response = await client.PostAsJsonAsync($"/api/events/{eventId}/staff", new { email = participant.Email });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task AssignStaff_NewEmail_CreatesInactiveAccountWithCodeAndLoginFails()
    {
        var (organiser, eventId, _) = await AddEventAsync();
        var email = Unique("moi");

        var response = await As(organiser, Role.Organiser).PostAsJsonAsync($"/api/events/{eventId}/staff",
            new { email = email.ToUpperInvariant(), fullName = "Người Mới", phone = "0901234567", organization = "CLB" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await ReadJsonAsync(response);
        var code = body.GetProperty("activationCode").GetString();
        Assert.Matches("^[ABCDEFGHJKLMNPQRSTUVWXYZ23456789]{8}$", code);
        Assert.True(body.GetProperty("accountCreated").GetBoolean());
        Assert.False(body.GetProperty("isActivated").GetBoolean());

        var user = await factory.FindUserAsync(email);
        Assert.NotNull(user);
        Assert.Null(user.PasswordHash);
        Assert.Equal([Role.Staff, Role.Participant], user.Roles.Select(r => r.Role).Order());
        // BR-08: chỉ lưu hash
        Assert.True(BCrypt.Net.BCrypt.Verify(code, user.ActivationCodeHash));
        // #181: hash mã kích hoạt dùng work factor thấp
        Assert.StartsWith("$2a$04$", user.ActivationCodeHash, StringComparison.Ordinal);

        var login = await factory.CreateClient().PostAsJsonAsync("/api/auth/login", new { email, password = Password });
        Assert.Equal(HttpStatusCode.Unauthorized, login.StatusCode);
    }

    [Fact]
    public async Task AssignStaff_NewEmailWithoutFullName_Returns400()
    {
        var (organiser, eventId, _) = await AddEventAsync();

        var response = await As(organiser, Role.Organiser).PostAsJsonAsync($"/api/events/{eventId}/staff", new { email = Unique("thieu.ten") });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.True((await ReadJsonAsync(response)).GetProperty("errors").TryGetProperty("fullName", out _));
    }

    [Fact]
    public async Task AssignStaff_InactiveAccountAgain_NewCodeReplacesOld()
    {
        var (organiser, eventA, _) = await AddEventAsync(organiserId: null);
        var (_, eventB, _) = await AddEventAsync(organiser);
        var email = Unique("chua.kich.hoat");
        var client = As(organiser, Role.Organiser);

        var first = await ReadJsonAsync(await client.PostAsJsonAsync($"/api/events/{eventA}/staff", new { email, fullName = "Chưa Kích Hoạt" }));
        var second = await ReadJsonAsync(await client.PostAsJsonAsync($"/api/events/{eventB}/staff", new { email }));

        var oldCode = first.GetProperty("activationCode").GetString();
        var newCode = second.GetProperty("activationCode").GetString();
        Assert.NotNull(newCode);
        Assert.False(second.GetProperty("accountCreated").GetBoolean());
        var hash = (await factory.FindUserAsync(email))!.ActivationCodeHash;
        Assert.True(BCrypt.Net.BCrypt.Verify(newCode, hash));
        Assert.False(oldCode != newCode && BCrypt.Net.BCrypt.Verify(oldCode, hash));
    }

    [Fact]
    public async Task AssignStaff_InactiveAccountInvitedByOtherOrganiser_AssignsWithoutNewCode()
    {
        // BR-08, #191: Organiser B gán người do A mời → không nhận mã, mã A đã báo cho người đó vẫn dùng được
        var (organiserA, eventA, _) = await AddEventAsync();
        var (organiserB, eventB, _) = await AddEventAsync();
        var email = Unique("moi.boi.a");

        var first = await ReadJsonAsync(await As(organiserA, Role.Organiser)
            .PostAsJsonAsync($"/api/events/{eventA}/staff", new { email, fullName = "Người Được Mời" }));
        var response = await As(organiserB, Role.Organiser).PostAsJsonAsync($"/api/events/{eventB}/staff", new { email });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await ReadJsonAsync(response);
        Assert.False(body.GetProperty("isActivated").GetBoolean());
        Assert.Equal(JsonValueKind.Null, body.GetProperty("activationCode").ValueKind);
        var hash = (await factory.FindUserAsync(email))!.ActivationCodeHash;
        Assert.True(BCrypt.Net.BCrypt.Verify(first.GetProperty("activationCode").GetString(), hash));
    }

    [Fact]
    public async Task AssignStaff_InactiveAccountRemovedByInviterThenOtherOrganiser_NoNewCode()
    {
        // BR-08, #191: A mời → A gỡ (không còn liên kết) → B gán: không nhận mã, mã A đã báo vẫn dùng được
        var (organiserA, eventA, _) = await AddEventAsync();
        var (organiserB, eventB, _) = await AddEventAsync();
        var email = Unique("moi.roi.go");
        var clientA = As(organiserA, Role.Organiser);
        var first = await ReadJsonAsync(await clientA.PostAsJsonAsync($"/api/events/{eventA}/staff", new { email, fullName = "Người Bị Gỡ" }));
        Assert.Equal(HttpStatusCode.NoContent, (await clientA.DeleteAsync($"/api/events/{eventA}/staff/{first.GetProperty("userId").GetInt32()}")).StatusCode);

        var response = await As(organiserB, Role.Organiser).PostAsJsonAsync($"/api/events/{eventB}/staff", new { email });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(JsonValueKind.Null, (await ReadJsonAsync(response)).GetProperty("activationCode").ValueKind);
        var hash = (await factory.FindUserAsync(email))!.ActivationCodeHash;
        Assert.True(BCrypt.Net.BCrypt.Verify(first.GetProperty("activationCode").GetString(), hash));
    }

    [Fact]
    public async Task AssignStaff_InactiveAccountWithoutLinksByInviter_NoNewCode()
    {
        // BR-08, #191: không còn liên kết thì không biết ai đã mời, kể cả Organiser đã mời cũng nhờ Admin cấp lại
        var (organiser, eventA, _) = await AddEventAsync();
        var (_, eventB, _) = await AddEventAsync(organiser);
        var email = Unique("go.roi.gan.lai");
        var client = As(organiser, Role.Organiser);
        var first = await ReadJsonAsync(await client.PostAsJsonAsync($"/api/events/{eventA}/staff", new { email, fullName = "Gán Lại" }));
        await client.DeleteAsync($"/api/events/{eventA}/staff/{first.GetProperty("userId").GetInt32()}");

        var response = await client.PostAsJsonAsync($"/api/events/{eventB}/staff", new { email });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(JsonValueKind.Null, (await ReadJsonAsync(response)).GetProperty("activationCode").ValueKind);
    }

    [Fact]
    public async Task AssignSpeaker_InactiveAccountWithRegistrationAtOtherOrganiser_NoNewCode()
    {
        // BR-08, #191: tài khoản tạo khi nhập XML có lượt đăng ký ở sự kiện của A
        var (_, _, sessionA) = await AddEventAsync();
        var (organiserB, _, sessionB) = await AddEventAsync();
        var user = await factory.AddUserAsync(Unique("nhap.xml"), null, "Người Nhập XML", Role.Participant);
        await AddRegistrationAsync(user.Id, sessionA);

        var response = await As(organiserB, Role.Organiser).PostAsJsonAsync($"/api/sessions/{sessionB}/speakers", new { email = user.Email });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(JsonValueKind.Null, (await ReadJsonAsync(response)).GetProperty("activationCode").ValueKind);
        Assert.Null((await factory.FindUserAsync(user.Email))!.ActivationCodeHash);
    }

    [Fact]
    public async Task AssignStaff_AdminReassignsInactiveAccountOfOtherOrganiser_NewCode()
    {
        // BR-08, #191: Admin cấp lại được mã cho người làm mất mã
        var (organiserA, eventA, _) = await AddEventAsync();
        var (_, eventB, _) = await AddEventAsync();
        var admin = await factory.AddUserAsync(Unique("admin"), Password, Role.Admin);
        var email = Unique("mat.ma");
        await As(organiserA, Role.Organiser).PostAsJsonAsync($"/api/events/{eventA}/staff", new { email, fullName = "Người Mất Mã" });

        var response = await As(admin.Id, Role.Admin).PostAsJsonAsync($"/api/events/{eventB}/staff", new { email });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var code = (await ReadJsonAsync(response)).GetProperty("activationCode").GetString();
        Assert.NotNull(code);
        Assert.True(BCrypt.Net.BCrypt.Verify(code, (await factory.FindUserAsync(email))!.ActivationCodeHash));
    }

    [Fact]
    public async Task AssignStaff_ExistingAccountWithOtherName_ProfileUnchanged()
    {
        var (organiser, eventId, _) = await AddEventAsync();
        var participant = await factory.AddUserAsync(Unique("giu.ten"), Password, "Tên Gốc", Role.Participant);

        var response = await As(organiser, Role.Organiser).PostAsJsonAsync($"/api/events/{eventId}/staff",
            new { email = participant.Email, fullName = "Tên Khác", phone = "0999999999" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var user = await factory.FindUserAsync(participant.Email);
        Assert.Equal("Tên Gốc", user!.FullName);
        Assert.Null(user.Phone);
    }

    [Fact]
    public async Task Staff_OtherOrganisersEvent_Returns403()
    {
        var (_, eventId, _) = await AddEventAsync();
        var (otherOrganiser, _, _) = await AddEventAsync();
        var client = As(otherOrganiser, Role.Organiser);

        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync($"/api/events/{eventId}/staff")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden,
            (await client.PostAsJsonAsync($"/api/events/{eventId}/staff", new { email = Unique("x"), fullName = "Ai Đó" })).StatusCode);
    }

    [Fact]
    public async Task Staff_MissingEvent_Returns404()
    {
        var admin = await factory.AddUserAsync(Unique("admin"), Password, Role.Admin);

        var response = await As(admin, Role.Admin).GetAsync("/api/events/999999/staff");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task ListStaff_AdminAfterAssign_ReturnsAssignedPerson()
    {
        var (organiser, eventId, _) = await AddEventAsync();
        var participant = await factory.AddUserAsync(Unique("liet.ke"), Password, "Liệt Kê", Role.Participant);
        await As(organiser, Role.Organiser).PostAsJsonAsync($"/api/events/{eventId}/staff", new { email = participant.Email });
        var admin = await factory.AddUserAsync(Unique("admin"), Password, Role.Admin);

        var list = await ReadJsonAsync(await As(admin, Role.Admin).GetAsync($"/api/events/{eventId}/staff"));

        var item = Assert.Single(list.EnumerateArray());
        Assert.Equal(participant.Id, item.GetProperty("userId").GetInt32());
        Assert.True(item.GetProperty("isActivated").GetBoolean());
    }

    [Fact]
    public async Task RemoveStaff_Assigned_KeepsAccountAndRole()
    {
        var (organiser, eventId, _) = await AddEventAsync();
        var participant = await factory.AddUserAsync(Unique("go"), Password, Role.Participant);
        var client = As(organiser, Role.Organiser);
        await client.PostAsJsonAsync($"/api/events/{eventId}/staff", new { email = participant.Email });

        var response = await client.DeleteAsync($"/api/events/{eventId}/staff/{participant.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Empty((await ReadJsonAsync(await client.GetAsync($"/api/events/{eventId}/staff"))).EnumerateArray());
        var user = await factory.FindUserAsync(participant.Email);
        Assert.Contains(user!.Roles, r => r.Role == Role.Staff);
        var login = await factory.CreateClient().PostAsJsonAsync("/api/auth/login", new { email = participant.Email, password = Password });
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
    }

    [Fact]
    public async Task RemoveStaff_NotAssigned_Returns404()
    {
        var (organiser, eventId, _) = await AddEventAsync();

        var response = await As(organiser, Role.Organiser).DeleteAsync($"/api/events/{eventId}/staff/{organiser}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task AssignSpeaker_Session_ShowsOnPublicEventDetail()
    {
        var (organiser, eventId, sessionId) = await AddEventAsync(status: EventStatus.Published);

        var response = await As(organiser, Role.Organiser).PostAsJsonAsync($"/api/sessions/{sessionId}/speakers",
            new { email = Unique("dien.gia"), fullName = "Diễn Giả", organization = "FPT Software" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var detail = await ReadJsonAsync(await factory.CreateClient().GetAsync($"/api/events/{eventId}"));
        var session = detail.GetProperty("sessions").EnumerateArray().Single(s => s.GetProperty("id").GetInt32() == sessionId);
        Assert.Contains("Diễn Giả", session.GetProperty("speakers").EnumerateArray().Select(s => s.GetString()));
    }

    [Fact]
    public async Task AssignSpeaker_AlreadyAssigned_Returns409()
    {
        var (organiser, _, sessionId) = await AddEventAsync();
        var speaker = await factory.AddUserAsync(Unique("speaker"), Password, "Diễn Giả", Role.Participant, Role.Speaker);
        var client = As(organiser, Role.Organiser);
        await client.PostAsJsonAsync($"/api/sessions/{sessionId}/speakers", new { email = speaker.Email });

        var response = await client.PostAsJsonAsync($"/api/sessions/{sessionId}/speakers", new { email = speaker.Email });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Speakers_OtherOrganisersSession_Returns403AndMissingSession404()
    {
        var (_, _, sessionId) = await AddEventAsync();
        var (otherOrganiser, _, _) = await AddEventAsync();
        var client = As(otherOrganiser, Role.Organiser);

        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync($"/api/sessions/{sessionId}/speakers")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync("/api/sessions/999999/speakers")).StatusCode);
    }

    [Fact]
    public async Task RemoveSpeaker_Assigned_Returns204()
    {
        var (organiser, _, sessionId) = await AddEventAsync();
        var speaker = await factory.AddUserAsync(Unique("go.speaker"), Password, Role.Participant);
        var client = As(organiser, Role.Organiser);
        await client.PostAsJsonAsync($"/api/sessions/{sessionId}/speakers", new { email = speaker.Email });

        var response = await client.DeleteAsync($"/api/sessions/{sessionId}/speakers/{speaker.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Empty((await ReadJsonAsync(await client.GetAsync($"/api/sessions/{sessionId}/speakers"))).EnumerateArray());
    }

    [Fact]
    public async Task MySpeakerSessions_TwoSessionsInTwoEvents_ReturnsBoth()
    {
        var (organiserA, _, sessionA) = await AddEventAsync();
        var (organiserB, _, sessionB) = await AddEventAsync();
        var (_, _, otherSession) = await AddEventAsync();
        var speaker = await factory.AddUserAsync(Unique("hai.phien"), Password, "Hai Phiên", Role.Participant, Role.Speaker);
        await As(organiserA, Role.Organiser).PostAsJsonAsync($"/api/sessions/{sessionA}/speakers", new { email = speaker.Email });
        await As(organiserB, Role.Organiser).PostAsJsonAsync($"/api/sessions/{sessionB}/speakers", new { email = speaker.Email });

        var response = await As(speaker.Id, Role.Speaker).GetAsync("/api/me/speaker-sessions");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var ids = (await ReadJsonAsync(response)).EnumerateArray().Select(s => s.GetProperty("sessionId").GetInt32()).ToList();
        Assert.Equal([sessionA, sessionB], ids.Order());
        Assert.DoesNotContain(otherSession, ids);
    }

    [Fact]
    public async Task MySpeakerSessions_RegistrationCount_OnlySeatHolders()
    {
        var (organiser, _, sessionId) = await AddEventAsync();
        var speaker = await factory.AddUserAsync(Unique("dem"), Password, "Đếm Lượt", Role.Participant, Role.Speaker);
        await As(organiser, Role.Organiser).PostAsJsonAsync($"/api/sessions/{sessionId}/speakers", new { email = speaker.Email });
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            foreach (var status in Enum.GetValues<RegistrationStatus>())
            {
                db.Registrations.Add(new Registration
                {
                    Code = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant(),
                    SessionId = sessionId,
                    Status = status,
                    RegisteredAt = DateTimeOffset.UtcNow,
                    UpdatedAt = DateTimeOffset.UtcNow,
                    Participant = new User { Email = Unique("luot"), PasswordHash = "x", FullName = "Người Đăng Ký", CreatedAt = DateTimeOffset.UtcNow },
                });
            }

            await db.SaveChangesAsync();
        }

        var body = await ReadJsonAsync(await As(speaker.Id, Role.Speaker).GetAsync("/api/me/speaker-sessions"));

        // FR-SP-01: Confirmed + Attended + Absent, không tính Waitlisted, Cancelled
        Assert.Equal(3, Assert.Single(body.EnumerateArray()).GetProperty("registrationCount").GetInt32());
    }

    [Fact]
    public async Task MySpeakerSessions_Participant_Returns403()
    {
        var participant = await factory.AddUserAsync(Unique("khong.phai.speaker"), Password, Role.Participant);

        var response = await As(participant.Id, Role.Participant).GetAsync("/api/me/speaker-sessions");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    private static string Unique(string prefix) => $"{prefix}.{Guid.NewGuid():N}@staffing.vn";

    private HttpClient As(User user, Role role) => As(user.Id, role);

    private HttpClient As(int userId, Role role)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TestTokens.Create(userId, role.ToString()));
        return client;
    }

    /// <summary>Tạo Organiser (nếu chưa có) + sự kiện có 1 phiên; trả id Organiser, sự kiện, phiên.</summary>
    private async Task<(int OrganiserId, int EventId, int SessionId)> AddEventAsync(
        int? organiserId = null, EventStatus status = EventStatus.Draft)
    {
        var ownerId = organiserId ?? (await factory.AddUserAsync(Unique("organiser"), Password, Role.Organiser)).Id;

        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var start = DateTimeOffset.UtcNow.AddDays(10);
        var ev = new Event
        {
            Name = "Sự kiện thử",
            Category = new Category { Name = $"Loại {Guid.NewGuid():N}" },
            OrganiserId = ownerId,
            StartAt = start,
            EndAt = start.AddHours(4),
            RegistrationDeadline = start.AddDays(-1),
            Status = status,
        };
        var session = new Session
        {
            Title = "Phiên 1",
            Venue = new Venue { Name = $"Hội trường {Guid.NewGuid():N}", Address = "Hà Nội", Capacity = 100 },
            StartAt = start,
            EndAt = start.AddHours(1),
            Capacity = 50,
        };
        ev.Sessions.Add(session);
        db.Events.Add(ev);
        await db.SaveChangesAsync();
        return (ownerId, ev.Id, session.Id);
    }

    private async Task AddRegistrationAsync(int participantId, int sessionId)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Registrations.Add(new Registration
        {
            Code = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant(),
            SessionId = sessionId,
            ParticipantId = participantId,
            Status = RegistrationStatus.Confirmed,
            Source = RegistrationSource.XmlImport,
            RegisteredAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow,
        });
        await db.SaveChangesAsync();
    }

    private static async Task<JsonElement> ReadJsonAsync(HttpResponseMessage response) =>
        JsonElement.Parse(await response.Content.ReadAsStringAsync());
}
