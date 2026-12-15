using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using SEvent.Entities;
using SEvent.Models;
using SEvent.Tests.Attendance;
using SEvent.Tests.Infrastructure;

namespace SEvent.Tests.EndToEnd;

/// <summary>
/// Luồng chính <c>srs/00-overview.md</c> mục 8 qua HTTP: Create → Publish → Register → Confirm/Waitlist
/// → Attend → Feedback → Eligibility → Certificate, kèm quy tắc biên capacity = 2 (BR-22, BR-23).
/// </summary>
public class MainFlowApiTests(AttendanceApiFactory factory) : IClassFixture<AttendanceApiFactory>
{
    // Sự kiện 08:00–11:00 giờ VN ngày 25/12, phiên 08:00–10:00
    private static readonly DateTimeOffset Start = new(2026, 12, 25, 1, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task MainFlow_CreateToCertificate_OnlyAttendedParticipantGetsCertificate()
    {
        factory.Clock.Now = Start.AddDays(-5);
        var admin = await factory.AddUserAsync("admin@e2e.vn", "x", "Quản Trị", Role.Admin);
        var organiser = await factory.AddUserAsync("organiser@e2e.vn", "x", "Ban Tổ Chức", Role.Organiser);
        var staff = await factory.AddUserAsync("staff@e2e.vn", "x", "Nhân Viên", Role.Staff);
        var p1 = await factory.AddUserAsync("p1@e2e.vn", "x", "Người Một", Role.Participant);
        var p2 = await factory.AddUserAsync("p2@e2e.vn", "x", "Người Hai", Role.Participant);
        var p3 = await factory.AddUserAsync("p3@e2e.vn", "x", "Người Ba", Role.Participant);
        var (categoryId, venueId) = await AddCategoryAndVenueAsync();

        // 1. Admin tạo sự kiện Draft, gán Organiser (FR-AD-06)
        var created = await As(admin, Role.Admin).PostAsJsonAsync("/api/events", new
        {
            name = "Hội thảo E2E",
            categoryId,
            organiserId = organiser.Id,
            startAt = Start,
            endAt = Start.AddHours(3),
            registrationDeadline = Start.AddDays(-1),
        });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var eventId = (await ReadJsonAsync(created, HttpStatusCode.Created)).GetProperty("id").GetInt32();

        // 2. Chuẩn bị: phiên capacity = 2 (FR-OR-03), gán Staff (FR-OR-04)
        var organiserClient = As(organiser, Role.Organiser);
        var session = await organiserClient.PostAsJsonAsync($"/api/events/{eventId}/sessions", new
        {
            title = "Phiên 1",
            venueId,
            startAt = Start,
            endAt = Start.AddHours(2),
            capacity = 2,
        });
        Assert.Equal(HttpStatusCode.Created, session.StatusCode);
        var sessionId = (await ReadJsonAsync(session, HttpStatusCode.Created)).GetProperty("id").GetInt32();
        Assert.Equal(HttpStatusCode.Created, (await organiserClient.PostAsJsonAsync($"/api/events/{eventId}/staff", new { email = staff.Email })).StatusCode);

        // 3. Công bố (FR-OR-02)
        await ChangeStatusAsync(organiserClient, eventId, "Published");

        // 4. Đăng ký: người 1, 2 Confirmed; người 3 Waitlisted số 1 (BR-22)
        var r1 = await RegisterAsync(p1, sessionId);
        var r2 = await RegisterAsync(p2, sessionId);
        var r3 = await RegisterAsync(p3, sessionId);
        Assert.Equal("Confirmed", r1.GetProperty("status").GetString());
        Assert.Equal("Confirmed", r2.GetProperty("status").GetString());
        Assert.Equal("Waitlisted", r3.GetProperty("status").GetString());
        Assert.Equal(1, r3.GetProperty("waitlistPosition").GetInt32());

        // 5. Người 2 hủy, người 3 tự lên Confirmed (BR-23)
        var cancel = await As(p2, Role.Participant).PostAsync($"/api/registrations/{Id(r2)}/cancel", null);
        Assert.Equal(HttpStatusCode.OK, cancel.StatusCode);
        var promoted = await ReadJsonAsync(await As(p3, Role.Participant).GetAsync($"/api/registrations/{Id(r3)}"), HttpStatusCode.OK);
        Assert.Equal("Confirmed", promoted.GetProperty("status").GetString());

        // 6. Đóng đăng ký
        await ChangeStatusAsync(organiserClient, eventId, "RegistrationClosed");

        // 7. Điểm danh: Staff check-in người 1; hết phiên thì chốt, người 3 thành Absent (BR-28, BR-29)
        var staffClient = As(staff, Role.Staff);
        factory.Clock.Now = Start;
        var checkIn = await staffClient.PostAsJsonAsync($"/api/sessions/{sessionId}/attendance/check-in", new { keyword = r1.GetProperty("code").GetString() });
        Assert.Equal("Attended", (await ReadJsonAsync(checkIn, HttpStatusCode.OK)).GetProperty("status").GetString());
        factory.Clock.Now = Start.AddHours(2).AddMinutes(1);
        var finalized = await ReadJsonAsync(await staffClient.PostAsync($"/api/sessions/{sessionId}/attendance/finalize", null), HttpStatusCode.OK);
        Assert.Equal(1, finalized.GetProperty("markedAbsent").GetInt32());

        // 8. Đánh giá: chỉ lượt Attended gửi được (BR-31)
        var feedback = await As(p1, Role.Participant).PostAsJsonAsync($"/api/registrations/{Id(r1)}/feedback", new { rating = 5, comment = "Hay" });
        Assert.Equal(HttpStatusCode.Created, feedback.StatusCode);
        var absentFeedback = await As(p3, Role.Participant).PostAsJsonAsync($"/api/registrations/{Id(r3)}/feedback", new { rating = 1 });
        Assert.Equal("INVALID_STATE", (await ReadJsonAsync(absentFeedback, HttpStatusCode.UnprocessableEntity)).GetProperty("code").GetString());

        // 9. Hoàn thành sau khi sự kiện kết thúc
        factory.Clock.Now = Start.AddHours(3).AddMinutes(1);
        await ChangeStatusAsync(organiserClient, eventId, "Completed");

        // 10. Xét + cấp: chỉ người 1 đủ điều kiện (BR-34, BR-35)
        var eligibility = await ReadJsonAsync(await organiserClient.GetAsync($"/api/events/{eventId}/certificates/eligibility"), HttpStatusCode.OK);
        Assert.Equal(1, eligibility.GetProperty("eligibleCount").GetInt32());
        var issued = await ReadJsonAsync(await organiserClient.PostAsync($"/api/events/{eventId}/certificates/issue", null), HttpStatusCode.OK);
        Assert.Equal(1, issued.GetProperty("issued").GetInt32());

        // 11. Nhận chứng nhận
        var mine = await ReadJsonAsync(await As(p1, Role.Participant).GetAsync("/api/me/certificates"), HttpStatusCode.OK);
        Assert.Equal(eventId, Assert.Single(mine.EnumerateArray()).GetProperty("eventId").GetInt32());
        var none = await ReadJsonAsync(await As(p3, Role.Participant).GetAsync("/api/me/certificates"), HttpStatusCode.OK);
        Assert.Empty(none.EnumerateArray());
    }

    private async Task<JsonElement> RegisterAsync(User participant, int sessionId)
    {
        var response = await As(participant, Role.Participant).PostAsync($"/api/sessions/{sessionId}/registrations", null);
        return await ReadJsonAsync(response, HttpStatusCode.Created);
    }

    private static async Task ChangeStatusAsync(HttpClient client, int eventId, string toStatus)
    {
        var response = await client.PostAsJsonAsync($"/api/events/{eventId}/status", new { toStatus });
        Assert.True(response.IsSuccessStatusCode, $"{toStatus}: {await response.Content.ReadAsStringAsync()}");
    }

    private async Task<(int CategoryId, int VenueId)> AddCategoryAndVenueAsync()
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var category = new Category { Name = "Hội thảo E2E" };
        var venue = new Venue { Name = "Hội trường E2E", Address = "Hà Nội", Capacity = 200 };
        db.AddRange(category, venue);
        await db.SaveChangesAsync();
        return (category.Id, venue.Id);
    }

    private HttpClient As(User user, Role role)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TestTokens.Create(user.Id, role.ToString()));
        return client;
    }

    private static int Id(JsonElement registration) => registration.GetProperty("id").GetInt32();

    /// <summary>Kiểm tra status trước khi đọc JSON, sai thì báo status và body thật thay vì <see cref="KeyNotFoundException"/>.</summary>
    private static async Task<JsonElement> ReadJsonAsync(HttpResponseMessage response, HttpStatusCode expected)
    {
        var body = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == expected, $"{response.StatusCode}: {body}");
        return JsonElement.Parse(body);
    }
}
