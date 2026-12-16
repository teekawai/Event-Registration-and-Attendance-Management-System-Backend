using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SEvent.Entities;
using SEvent.Models;
using SEvent.Services.Xml;
using SEvent.Tests.Infrastructure;

namespace SEvent.Tests.Xml;

/// <summary>Tiêu chí chấp nhận của FR-OR-13, FR-OR-14 và BR-50…BR-56.</summary>
public class XmlApiTests(InMemoryApiFactory factory) : IClassFixture<InMemoryApiFactory>
{
    private const string Category = "Hội thảo XML";

    [Fact]
    public async Task Export_AllStatuses_ValidAgainstXsdAndSortedBySessionThenRegisteredAt()
    {
        var e = await AddEventAsync();
        var statuses = new[] { RegistrationStatus.Absent, RegistrationStatus.Confirmed, RegistrationStatus.Cancelled };
        for (var i = 0; i < statuses.Length; i++)
        {
            await AddRegistrationAsync(e.Session2, statuses[i], e.Now.AddMinutes(-10 + i));
        }

        await AddRegistrationAsync(e.Session1, RegistrationStatus.Waitlisted, e.Now.AddMinutes(-1));
        await AddRegistrationAsync(e.Session1, RegistrationStatus.Attended, e.Now.AddMinutes(-5));

        var response = await As(e.OrganiserId, Role.Organiser).GetAsync($"/api/events/{e.EventId}/registrations/export");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal($"registrations-event-{e.EventId}.xml", response.Content.Headers.ContentDisposition?.FileNameStar ?? response.Content.Headers.ContentDisposition?.FileName);
        var content = await response.Content.ReadAsStringAsync();
        Assert.Empty(ValidateAgainstXsd(content));
        var doc = XDocument.Parse(content);
        var rows = doc.Root!.Elements("registration").Select(r => (Session: int.Parse(r.Element("sessionId")!.Value, CultureInfo.InvariantCulture), Status: r.Element("status")!.Value)).ToList();
        Assert.Equal(
            [(e.Session1, "Attended"), (e.Session1, "Waitlisted"), (e.Session2, "Absent"), (e.Session2, "Confirmed"), (e.Session2, "Cancelled")],
            rows);
        Assert.Equal(Category, doc.Root.Element("registration")!.Element("categoryName")!.Value);
    }

    [Fact]
    public async Task Export_NoRegistrations_EmptyRootStillValid()
    {
        var e = await AddEventAsync();

        var content = await (await As(e.OrganiserId, Role.Organiser).GetAsync($"/api/events/{e.EventId}/registrations/export")).Content.ReadAsStringAsync();

        Assert.Empty(ValidateAgainstXsd(content));
        Assert.Empty(XDocument.Parse(content).Root!.Elements());
    }

    [Fact]
    public async Task Import_25RowsWith3NewEmails_ImportsAllAndReturnsCodes()
    {
        var e = await AddEventAsync();
        var existing = new List<string>();
        for (var i = 0; i < 22; i++)
        {
            existing.Add(await AddParticipantAsync());
        }

        var newEmails = Enumerable.Range(0, 3).Select(_ => $"moi.{Guid.NewGuid():N}@xml.vn").ToList();
        var rows = existing.Concat(newEmails).Select(email => Row(e, email, e.Session1, "Confirmed")).ToList();

        var response = await Import(e, Xml(e.EventId, rows));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await ReadJsonAsync(response);
        Assert.Equal(25, body.GetProperty("imported").GetInt32());
        Assert.Equal(3, body.GetProperty("createdAccounts").GetInt32());
        var codes = body.GetProperty("activationCodes").EnumerateArray().ToList();
        Assert.Equal(newEmails.Order(), codes.Select(c => c.GetProperty("email").GetString()).Order());

        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var imported = await db.Registrations.Include(r => r.StatusHistory).Where(r => r.SessionId == e.Session1).ToListAsync();
        Assert.Equal(25, imported.Count);
        Assert.All(imported, r => Assert.Equal(RegistrationSource.XmlImport, r.Source));
        Assert.All(imported, r => Assert.Equal(e.OrganiserId, Assert.Single(r.StatusHistory).ChangedById));
        var created = await db.Users.Include(u => u.Roles).SingleAsync(u => u.Email == newEmails[0]);
        Assert.Null(created.PasswordHash);
        Assert.Equal([Role.Participant], created.Roles.Select(r => r.Role));
        var code = codes.Single(c => c.GetProperty("email").GetString() == newEmails[0]).GetProperty("activationCode").GetString();
        Assert.True(BCrypt.Net.BCrypt.Verify(code, created.ActivationCodeHash));
        // #181: 2000 email mới không làm đầy CPU
        Assert.StartsWith("$2a$04$", created.ActivationCodeHash, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Import_TwoSchemaErrorsAndOneBusinessError_ReturnsOnlySchemaErrorsAndWritesNothing()
    {
        var e = await AddEventAsync();
        var rows = new[]
        {
            Row(e, "khong-phai-email", e.Session1, "Confirmed"),
            Row(e, await AddParticipantAsync(), e.Session1, "Dangky"),
            Row(e, await AddParticipantAsync(), 999999, "Confirmed"),
        };

        var response = await Import(e, Xml(e.EventId, rows));

        var body = await AssertXmlInvalidAsync(response, "Schema");
        var errors = body.GetProperty("xmlErrors").EnumerateArray().ToList();
        Assert.Equal(2, errors.Count);
        Assert.Equal([1, 2], errors.Select(x => x.GetProperty("row").GetInt32()));
        Assert.True(body.GetProperty("errors").TryGetProperty("rows[1].email", out _));
        Assert.Equal(0, await CountRegistrationsAsync(e.Session1));
    }

    [Fact]
    public async Task Import_IdBeyondIntRange_SchemaErrorNot500()
    {
        var e = await AddEventAsync();
        var rows = new[] { Row(e, await AddParticipantAsync(), e.Session1, "Confirmed", eventId: 0) };
        var content = Xml(e.EventId, rows)
            .Replace("<eventId>0</eventId>", "<eventId>99999999999</eventId>", StringComparison.Ordinal)
            .Replace($"<sessionId>{e.Session1}</sessionId>", "<sessionId>99999999999</sessionId>", StringComparison.Ordinal)
            .Replace($"eventId=\"{e.EventId}\"", "eventId=\"99999999999\"", StringComparison.Ordinal);

        var body = await AssertXmlInvalidAsync(await Import(e, content), "Schema");

        var fields = body.GetProperty("xmlErrors").EnumerateArray().Select(x => x.GetProperty("field").GetString()).ToList();
        Assert.Equal(3, fields.Count);
        Assert.Contains("eventId", fields);
        Assert.Contains("sessionId", fields);
    }

    [Fact]
    public async Task Import_LastRowDuplicatesFirst_RejectsWholeFile()
    {
        var e = await AddEventAsync();
        var email = await AddParticipantAsync();
        var rows = new[]
        {
            Row(e, email, e.Session1, "Confirmed"),
            Row(e, await AddParticipantAsync(), e.Session1, "Confirmed"),
            Row(e, email, e.Session1, "Waitlisted"),
        };

        var response = await Import(e, Xml(e.EventId, rows));

        var body = await AssertXmlInvalidAsync(response, "Business");
        var error = Assert.Single(body.GetProperty("xmlErrors").EnumerateArray());
        Assert.Equal(3, error.GetProperty("row").GetInt32());
        Assert.Equal(0, await CountRegistrationsAsync(e.Session1));
    }

    [Fact]
    public async Task Import_DoctypeWithExternalEntity_RejectedWithoutReadingFile()
    {
        var e = await AddEventAsync();
        var secret = Path.Combine(Path.GetTempPath(), $"sevent-xxe-{Guid.NewGuid():N}.txt");
        await File.WriteAllTextAsync(secret, "BI-MAT-KHONG-DUOC-DOC");
        try
        {
            var content = $"""
                <?xml version="1.0"?>
                <!DOCTYPE registrations [ <!ENTITY xxe SYSTEM "file://{secret}"> ]>
                <registrations eventId="{e.EventId}" exportedAt="2026-12-10T00:00:00Z">
                  <registration><email>a@b.vn</email><fullName>&xxe;</fullName><categoryName>{Category}</categoryName><eventId>{e.EventId}</eventId><sessionId>{e.Session1}</sessionId><sessionStartAt>{Iso(e.Session1Start)}</sessionStartAt><status>Confirmed</status></registration>
                </registrations>
                """;

            var response = await Import(e, content);

            var raw = await response.Content.ReadAsStringAsync();
            await AssertXmlInvalidAsync(response, "Schema");
            Assert.DoesNotContain("BI-MAT-KHONG-DUOC-DOC", raw, StringComparison.Ordinal);
            Assert.Equal(0, await CountRegistrationsAsync(e.Session1));
        }
        finally
        {
            File.Delete(secret);
        }
    }

    [Fact]
    public async Task Import_NotXml_SingleErrorLineZero()
    {
        var e = await AddEventAsync();

        var body = await AssertXmlInvalidAsync(await Import(e, "{\"day\": \"là JSON\"}"), "Schema");

        var error = Assert.Single(body.GetProperty("xmlErrors").EnumerateArray());
        Assert.Equal(0, error.GetProperty("line").GetInt32());
    }

    [Fact]
    public async Task Import_Over2Mb_SingleErrorLineZero()
    {
        var e = await AddEventAsync();
        var content = Xml(e.EventId, []) + new string(' ', (int)RegistrationXmlService.MaxFileBytes);

        var body = await AssertXmlInvalidAsync(await Import(e, content), "Schema");

        Assert.Equal(0, Assert.Single(body.GetProperty("xmlErrors").EnumerateArray()).GetProperty("line").GetInt32());
    }

    [Fact]
    public async Task Import_RequestOverSizeLimit_RejectedBeforeReadingWithXmlInvalid()
    {
        // #184: Content-Length vượt giới hạn → chặn trước model binding, vẫn đúng dạng lỗi FR-OR-14 2a
        var e = await AddEventAsync();
        var content = Xml(e.EventId, []) + new string(' ', (int)RegistrationXmlService.MaxRequestBytes);

        var body = await AssertXmlInvalidAsync(await Import(e, content), "Schema");

        var error = Assert.Single(body.GetProperty("xmlErrors").EnumerateArray());
        Assert.Equal(0, error.GetProperty("line").GetInt32());
        Assert.Equal("File vượt quá 2 MB.", error.GetProperty("message").GetString());
    }

    [Fact]
    public async Task Import_ChunkedRequestOverSizeLimit_XmlInvalid()
    {
        // #184: request chunked (không có Content-Length) vượt giới hạn bị cắt khi đọc form, vẫn trả lỗi FR-OR-14 2a
        var e = await AddEventAsync();
        var content = Xml(e.EventId, []) + new string(' ', (int)RegistrationXmlService.MaxRequestBytes);

        var body = await AssertXmlInvalidAsync(await Import(e, content, chunked: true), "Schema");

        Assert.Equal("File vượt quá 2 MB.", Assert.Single(body.GetProperty("xmlErrors").EnumerateArray()).GetProperty("message").GetString());
    }

    [Fact]
    public async Task Import_Over2000Rows_SingleError()
    {
        var e = await AddEventAsync();
        var rows = Enumerable.Range(0, RegistrationXmlService.MaxRows + 1)
            .Select(i => Row(e, $"r{i}@x.vn", e.Session1, "Waitlisted"));

        var body = await AssertXmlInvalidAsync(await Import(e, Xml(e.EventId, rows)), "Schema");

        Assert.Single(body.GetProperty("xmlErrors").EnumerateArray());
    }

    [Fact]
    public async Task Import_BusinessRuleViolations_EachReportedOnItsRow()
    {
        var e = await AddEventAsync();
        var organiserEmail = await factory.Services.CreateScope().ServiceProvider.GetRequiredService<AppDbContext>()
            .Users.Where(u => u.Id == e.OrganiserId).Select(u => u.Email).SingleAsync();
        var rows = new[]
        {
            Row(e, await AddParticipantAsync(), e.Session1, "Cancelled"),
            Row(e, organiserEmail, e.Session1, "Confirmed"),
            Row(e, await AddParticipantAsync(), e.Session1, "Confirmed", category: "Loại khác"),
            Row(e, await AddParticipantAsync(), e.Session1, "Confirmed", startAt: e.Session1Start.AddHours(1)),
            Row(e, await AddParticipantAsync(), e.Session1, "Confirmed", eventId: e.EventId + 1000),
        };

        var body = await AssertXmlInvalidAsync(await Import(e, Xml(e.EventId, rows)), "Business");

        var errors = body.GetProperty("xmlErrors").EnumerateArray()
            .Select(x => (x.GetProperty("row").GetInt32(), x.GetProperty("field").GetString())).ToList();
        Assert.Contains((1, "status"), errors);
        Assert.Contains((2, "email"), errors);
        Assert.Contains((3, "categoryName"), errors);
        Assert.Contains((4, "sessionStartAt"), errors);
        Assert.Contains((5, "eventId"), errors);
    }

    [Fact]
    public async Task Import_ConfirmedBeyondCapacityCountingRowsAbove_Rejected()
    {
        // Phiên 2 sức chứa 3, đã có 1 Attended: còn 2 chỗ. Thứ tự C, W, C, C: chỉ dòng 4 vượt;
        // dòng Waitlisted không được chiếm chỗ của dòng Confirmed bên dưới (BR-55)
        var e = await AddEventAsync();
        await AddRegistrationAsync(e.Session2, RegistrationStatus.Attended, e.Now.AddDays(-1));
        var rows = new[]
        {
            Row(e, await AddParticipantAsync(), e.Session2, "Confirmed"),
            Row(e, await AddParticipantAsync(), e.Session2, "Waitlisted"),
            Row(e, await AddParticipantAsync(), e.Session2, "Confirmed"),
            Row(e, await AddParticipantAsync(), e.Session2, "Confirmed"),
        };

        var body = await AssertXmlInvalidAsync(await Import(e, Xml(e.EventId, rows)), "Business");

        var error = Assert.Single(body.GetProperty("xmlErrors").EnumerateArray());
        Assert.Equal(4, error.GetProperty("row").GetInt32());
    }

    [Fact]
    public async Task Import_WaitlistedBeforeConfirmed_ConfirmedKeepsSeatWaitlistedStays()
    {
        // Còn 2 chỗ, thứ tự C, W, C: 2 dòng Confirmed lấy đủ chỗ, dòng Waitlisted giữ Waitlisted
        var e = await AddEventAsync();
        await AddRegistrationAsync(e.Session2, RegistrationStatus.Attended, e.Now.AddDays(-1));
        var rows = new[]
        {
            Row(e, await AddParticipantAsync(), e.Session2, "Confirmed"),
            Row(e, await AddParticipantAsync(), e.Session2, "Waitlisted"),
            Row(e, await AddParticipantAsync(), e.Session2, "Confirmed"),
        };

        var response = await Import(e, Xml(e.EventId, rows));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(
            [RegistrationStatus.Confirmed, RegistrationStatus.Waitlisted, RegistrationStatus.Confirmed],
            await ImportedStatusesAsync(e.Session2));
    }

    [Fact]
    public async Task Import_WaitlistedWhileSeatsFree_SavedAsConfirmedUntilFull()
    {
        // BR-22 mục 5 (chốt 10/12): còn chỗ thì Waitlisted được ghi Confirmed, tính cả các dòng phía trên
        var e = await AddEventAsync();
        await AddRegistrationAsync(e.Session2, RegistrationStatus.Attended, e.Now.AddDays(-1));
        var emails = new List<string>();
        for (var i = 0; i < 3; i++)
        {
            emails.Add(await AddParticipantAsync());
        }

        var response = await Import(e, Xml(e.EventId, emails.Select(m => Row(e, m, e.Session2, "Waitlisted"))));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(
            [RegistrationStatus.Confirmed, RegistrationStatus.Confirmed, RegistrationStatus.Waitlisted],
            await ImportedStatusesAsync(e.Session2));
    }

    /// <summary>Trạng thái các lượt nhập từ XML của phiên, theo thứ tự dòng trong file.</summary>
    private async Task<List<RegistrationStatus>> ImportedStatusesAsync(int sessionId)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        return await db.Registrations
            .Where(r => r.SessionId == sessionId && r.Source == RegistrationSource.XmlImport)
            .OrderBy(r => r.RegisteredAt)
            .Select(r => r.Status)
            .ToListAsync();
    }

    [Fact]
    public async Task Import_OverlappingSessionInSameFile_Rejected()
    {
        var e = await AddEventAsync(overlap: true);
        var email = await AddParticipantAsync();
        var rows = new[]
        {
            Row(e, email, e.Session1, "Confirmed"),
            Row(e, email, e.Session2, "Waitlisted"),
        };

        var body = await AssertXmlInvalidAsync(await Import(e, Xml(e.EventId, rows)), "Business");

        Assert.Equal(2, Assert.Single(body.GetProperty("xmlErrors").EnumerateArray()).GetProperty("row").GetInt32());
    }

    [Fact]
    public async Task Import_DraftEvent_Rejected()
    {
        var e = await AddEventAsync(status: EventStatus.Draft);

        await AssertXmlInvalidAsync(await Import(e, Xml(e.EventId, [Row(e, await AddParticipantAsync(), e.Session1, "Confirmed")])), "Business");
    }

    [Fact]
    public async Task Import_OtherOrganiser_Returns403_MissingEvent404()
    {
        var e = await AddEventAsync();
        var other = await AddEventAsync();

        var forbidden = await Import(e, Xml(e.EventId, []), other.OrganiserId);
        var missing = await As(e.OrganiserId, Role.Organiser).GetAsync("/api/events/999999/registrations/export");

        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Schema_Organiser_ReturnsXsd()
    {
        var response = await As(1, Role.Organiser).GetAsync("/api/xml/registrations.xsd");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("xs:schema", await response.Content.ReadAsStringAsync(), StringComparison.Ordinal);
    }

    private sealed record EventSetup(
        int EventId, int OrganiserId, int Session1, DateTimeOffset Session1Start, int Session2, DateTimeOffset Session2Start, DateTimeOffset Now);

    private async Task<HttpResponseMessage> Import(EventSetup e, string content, int? asUserId = null, bool chunked = false)
    {
        using var form = new MultipartFormDataContent();
        var file = new ByteArrayContent(Encoding.UTF8.GetBytes(content));
        file.Headers.ContentType = new MediaTypeHeaderValue("application/xml");
        form.Add(file, "file", "registrations.xml");
        using var request = new HttpRequestMessage(HttpMethod.Post, $"/api/events/{e.EventId}/registrations/import") { Content = form };
        // chunked: gửi không kèm Content-Length để thử giới hạn khi đọc body
        request.Headers.TransferEncodingChunked = chunked;
        return await As(asUserId ?? e.OrganiserId, Role.Organiser).SendAsync(request);
    }

    private static async Task<JsonElement> AssertXmlInvalidAsync(HttpResponseMessage response, string stage)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await ReadJsonAsync(response);
        Assert.Equal("XML_INVALID", body.GetProperty("code").GetString());
        Assert.Equal(stage, body.GetProperty("stage").GetString());
        return body;
    }

    private static string Row(
        EventSetup e, string email, int sessionId, string status,
        string category = Category, DateTimeOffset? startAt = null, int? eventId = null)
    {
        var start = startAt ?? (sessionId == e.Session2 ? e.Session2Start : e.Session1Start);
        return $"<registration><email>{email}</email><fullName>Người Nhập</fullName><phone>0901234567</phone>"
            + $"<categoryName>{category}</categoryName><eventId>{eventId ?? e.EventId}</eventId><sessionId>{sessionId}</sessionId>"
            + $"<sessionStartAt>{Iso(start)}</sessionStartAt><status>{status}</status></registration>";
    }

    private static string Xml(int eventId, IEnumerable<string> rows) =>
        $"<?xml version=\"1.0\" encoding=\"utf-8\"?>\n<registrations eventId=\"{eventId}\" exportedAt=\"2026-12-10T08:00:00+07:00\">\n"
        + string.Join("\n", rows) + "\n</registrations>";

    private static string Iso(DateTimeOffset value) => value.ToOffset(TimeSpan.FromHours(7)).ToString("yyyy-MM-dd'T'HH:mm:sszzz", CultureInfo.InvariantCulture);

    private static List<string> ValidateAgainstXsd(string content)
    {
        var errors = new List<string>();
        var settings = new XmlReaderSettings { ValidationType = ValidationType.Schema, Schemas = RegistrationXmlSchema.SchemaSet, DtdProcessing = DtdProcessing.Prohibit };
        settings.ValidationEventHandler += (_, args) => errors.Add(args.Message);
        using var reader = XmlReader.Create(new StringReader(content), settings);
        while (reader.Read())
        {
        }

        return errors;
    }

    private HttpClient As(int userId, Role role)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TestTokens.Create(userId, role.ToString()));
        return client;
    }

    private async Task<string> AddParticipantAsync()
    {
        var email = $"p.{Guid.NewGuid():N}@xml.vn";
        await factory.AddUserAsync(email, "matkhau123", "Người Có Sẵn", Role.Participant);
        return email;
    }

    /// <summary>Sự kiện Published: phiên 1 (sức chứa 30) và phiên 2 (sức chứa 3), cùng 1 Organiser mới.</summary>
    private async Task<EventSetup> AddEventAsync(EventStatus status = EventStatus.Published, bool overlap = false)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var now = DateTimeOffset.UtcNow;
        var start1 = new DateTimeOffset(now.Year, now.Month, now.Day, 2, 0, 0, TimeSpan.Zero).AddDays(10);
        var start2 = overlap ? start1.AddMinutes(30) : start1.AddHours(3);
        var organiser = new User { Email = $"org.{Guid.NewGuid():N}@xml.vn", PasswordHash = "x", FullName = "Nhà Tổ Chức", CreatedAt = now };
        organiser.Roles.Add(new UserRole { Role = Role.Organiser });
        var category = await db.Categories.FirstOrDefaultAsync(c => c.Name == Category) ?? new Category { Name = Category };
        var venue = new Venue { Name = $"Hội trường {Guid.NewGuid():N}", Address = "Hà Nội", Capacity = 100 };
        var ev = new Event
        {
            Name = "Sự kiện XML",
            Category = category,
            Organiser = organiser,
            StartAt = start1,
            EndAt = start2.AddHours(2),
            RegistrationDeadline = start1.AddDays(-1),
            Status = status,
        };
        var s1 = new Session { Title = "Phiên 1", Venue = venue, StartAt = start1, EndAt = start1.AddHours(1), Capacity = 30 };
        var s2 = new Session { Title = "Phiên 2", Venue = venue, StartAt = start2, EndAt = start2.AddHours(1), Capacity = 3 };
        ev.Sessions.Add(s1);
        ev.Sessions.Add(s2);
        db.Events.Add(ev);
        await db.SaveChangesAsync();
        return new EventSetup(ev.Id, organiser.Id, s1.Id, start1, s2.Id, start2, now);
    }

    private async Task AddRegistrationAsync(int sessionId, RegistrationStatus status, DateTimeOffset registeredAt)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Registrations.Add(new Registration
        {
            Code = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant(),
            SessionId = sessionId,
            Status = status,
            RegisteredAt = registeredAt,
            UpdatedAt = registeredAt,
            Participant = new User { Email = $"r.{Guid.NewGuid():N}@xml.vn", PasswordHash = "x", FullName = "Người Đăng Ký", CreatedAt = registeredAt },
        });
        await db.SaveChangesAsync();
    }

    private async Task<int> CountRegistrationsAsync(int sessionId)
    {
        using var scope = factory.Services.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<AppDbContext>().Registrations.CountAsync(r => r.SessionId == sessionId);
    }

    private static async Task<JsonElement> ReadJsonAsync(HttpResponseMessage response) =>
        JsonElement.Parse(await response.Content.ReadAsStringAsync());
}
