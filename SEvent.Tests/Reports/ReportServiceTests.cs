using System.Text;
using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;
using SEvent.Common.Errors;
using SEvent.Common.Paging;
using SEvent.Dtos.Reports;
using SEvent.Entities;
using SEvent.Models;
using SEvent.Repositories.Reports;
using SEvent.Services.Reports;
using SEvent.Tests.Infrastructure;

namespace SEvent.Tests.Reports;

/// <summary>
/// Ví dụ tính tay của report-spec.md mục 7 (cùng dữ liệu với doc/database/report-example-data.sql)
/// và tiêu chí chấp nhận của FR-AD-08, FR-AD-09, FR-OR-16, FR-OR-17.
/// </summary>
public sealed class ReportServiceTests : IDisposable
{
    private const int Organiser1 = 1;
    private const int Organiser2 = 2;
    private const int AdminId = 100;

    // 15/12/2026 giờ VN: mặc định 90 ngày là 17/09–15/12, chứa cả tháng 11
    private static readonly DateTimeOffset Now = new(2026, 12, 15, 3, 0, 0, TimeSpan.Zero);

    private readonly AppDbContext _db;
    private readonly FixedTimeProvider _time = new(Now);

    public ReportServiceTests()
    {
        _db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);
        Seed();
    }

    public void Dispose() => _db.Dispose();

    private static FakeCurrentUser Admin => new(AdminId, Role.Admin);

    private static ReportQuery November(int? eventId = null, ReportGroupBy? groupBy = null) => new()
    {
        From = new DateOnly(2026, 11, 1),
        To = new DateOnly(2026, 11, 30),
        EventId = eventId,
        GroupBy = groupBy,
    };

    private ReportService Service(FakeCurrentUser user) => new(new ReportRepository(_db), user, _time);

    private static DateTimeOffset Utc(string value) => DateTimeOffset.Parse(value, System.Globalization.CultureInfo.InvariantCulture);

    private void Seed()
    {
        _db.Categories.AddRange(new Category { Id = 1, Name = "Hội thảo" }, new Category { Id = 2, Name = "Ngày hội việc làm" });
        _db.Users.Add(new User { Id = AdminId, Email = "admin@example.com", FullName = "Admin", PasswordHash = "x" });
        _db.Users.Add(new User { Id = Organiser1, Email = "org1@example.com", FullName = "Organiser Một", PasswordHash = "x" });
        _db.Users.Add(new User { Id = Organiser2, Email = "org2@example.com", FullName = "Organiser Hai", PasswordHash = "x" });
        for (var id = 11; id <= 16; id++)
        {
            _db.Users.Add(new User { Id = id, Email = $"p{id - 10}@example.com", FullName = $"Người tham gia {id - 10}", PasswordHash = "x" });
        }

        _db.Venues.Add(new Venue { Id = 1, Name = "Hội trường A", Address = "Số 1", Capacity = 100 });
        _db.Events.AddRange(
            NewEvent(1, "Hội thảo AI", 1, Organiser1, EventStatus.Completed),
            NewEvent(2, "Ngày hội việc làm 2026", 2, Organiser2, EventStatus.Published),
            NewEvent(3, "Hội thảo đã hủy", 1, Organiser1, EventStatus.Cancelled));
        _db.Sessions.AddRange(
            NewSession(1, 1, "AI cơ bản", "2026-11-10T02:00:00+00:00", 4),
            NewSession(2, 1, "AI nâng cao", "2026-11-30T17:30:00+00:00", 3),
            NewSession(3, 2, "Gặp nhà tuyển dụng", "2026-10-31T17:00:00+00:00", 3),
            NewSession(4, 3, "Phiên của sự kiện đã hủy", "2026-11-15T02:00:00+00:00", 5));
        _db.Registrations.AddRange(
            NewRegistration(1, 1, 11, RegistrationStatus.Attended, "2026-11-01T01:00:00+00:00"),
            NewRegistration(2, 1, 12, RegistrationStatus.Attended, "2026-11-01T16:30:00+00:00"),
            NewRegistration(3, 1, 13, RegistrationStatus.Absent, "2026-11-01T17:30:00+00:00"),
            NewRegistration(4, 1, 16, RegistrationStatus.Attended, "2026-11-02T03:00:00+00:00"),
            NewRegistration(5, 1, 14, RegistrationStatus.Cancelled, "2026-11-03T02:00:00+00:00"),
            NewRegistration(6, 1, 15, RegistrationStatus.Waitlisted, "2026-11-03T05:00:00+00:00"),
            NewRegistration(7, 2, 11, RegistrationStatus.Confirmed, "2026-11-04T02:00:00+00:00"),
            NewRegistration(8, 3, 11, RegistrationStatus.Confirmed, "2026-10-20T02:00:00+00:00"),
            NewRegistration(9, 3, 12, RegistrationStatus.Confirmed, "2026-10-20T03:00:00+00:00"),
            NewRegistration(10, 3, 14, RegistrationStatus.Cancelled, "2026-10-25T02:00:00+00:00"),
            NewRegistration(11, 4, 11, RegistrationStatus.Cancelled, "2026-11-05T02:00:00+00:00"),
            NewRegistration(12, 4, 12, RegistrationStatus.Cancelled, "2026-11-05T03:00:00+00:00"));
        _db.Feedbacks.AddRange(
            new Feedback { RegistrationId = 1, Rating = 5 },
            new Feedback { RegistrationId = 2, Rating = 4 },
            new Feedback { RegistrationId = 4, Rating = 4 });
        _db.Certificates.AddRange(
            new Certificate { EventId = 1, ParticipantId = 11 },
            new Certificate { EventId = 1, ParticipantId = 12 },
            new Certificate { EventId = 1, ParticipantId = 16 });
        _db.SaveChanges();
    }

    private static Event NewEvent(int id, string name, int categoryId, int organiserId, EventStatus status) => new()
    {
        Id = id,
        Name = name,
        CategoryId = categoryId,
        OrganiserId = organiserId,
        Status = status,
        StartAt = Utc("2026-10-31T00:00:00+00:00"),
        EndAt = Utc("2026-12-02T00:00:00+00:00"),
        RegistrationDeadline = Utc("2026-10-30T00:00:00+00:00"),
    };

    private static Session NewSession(int id, int eventId, string title, string startAt, int capacity) => new()
    {
        Id = id,
        EventId = eventId,
        Title = title,
        VenueId = 1,
        StartAt = Utc(startAt),
        EndAt = Utc(startAt).AddHours(2),
        Capacity = capacity,
    };

    private static Registration NewRegistration(int id, int sessionId, int participantId, RegistrationStatus status, string registeredAt) => new()
    {
        Id = id,
        Code = $"CODE{id:D4}",
        SessionId = sessionId,
        ParticipantId = participantId,
        Status = status,
        RegisteredAt = Utc(registeredAt),
    };

    private static async Task AssertAppExceptionAsync(string code, Func<Task> action)
    {
        var ex = await Assert.ThrowsAsync<AppException>(action);
        Assert.Equal(code, ex.Code);
    }

    [Fact]
    public async Task GetSummaryAsync_WorkedExampleByCategory_MatchesHandCalculation()
    {
        var summary = await Service(Admin).GetSummaryAsync(November(groupBy: ReportGroupBy.Category), CancellationToken.None);

        Assert.Equal(new ReportKpisDto(7, 0.75m, 0.2222m, 0.8571m, 1, 4.33m, 1, 3), summary.Kpis);
        Assert.Equal(
            [
                new ReportRowDto(1, "Hội thảo", 0, 1, 1, 3, 1, 4, 5, 0.75m, 0.1667m, 1m, 4.33m, 3),
                new ReportRowDto(2, "Ngày hội việc làm", 2, 0, 1, 0, 0, 3, 2, null, 0.3333m, 0.6667m, null, 0),
            ],
            summary.Rows);
    }

    [Fact]
    public async Task GetSummaryAsync_SoftDeletedCategory_StillCounted()
    {
        // report-spec mục 1: loại sự kiện đã xóa mềm vẫn được tính
        (await _db.Categories.FindAsync(1))!.IsDeleted = true;
        await _db.SaveChangesAsync();

        var summary = await Service(Admin).GetSummaryAsync(November(groupBy: ReportGroupBy.Category), CancellationToken.None);

        Assert.Equal(new ReportKpisDto(7, 0.75m, 0.2222m, 0.8571m, 1, 4.33m, 1, 3), summary.Kpis);
        Assert.Contains(summary.Rows, r => r.GroupName == "Hội thảo");
    }

    [Fact]
    public async Task GetSummaryAsync_NoEventId_DefaultsToCategory()
    {
        var summary = await Service(Admin).GetSummaryAsync(November(), CancellationToken.None);

        Assert.Equal(["Hội thảo", "Ngày hội việc làm"], summary.Rows.Select(r => r.GroupName));
    }

    [Fact]
    public async Task GetSummaryAsync_OrganiserOwnEvent_DefaultsToSessionWithNullCertificatesPerRow()
    {
        var summary = await Service(new FakeCurrentUser(Organiser1, Role.Organiser))
            .GetSummaryAsync(November(eventId: 1), CancellationToken.None);

        var row = Assert.Single(summary.Rows);
        Assert.Equal("AI cơ bản", row.GroupName);
        Assert.Null(row.CertificatesIssued);
        Assert.Equal(3, summary.Kpis.CertificatesIssued);
    }

    [Fact]
    public async Task GetSummaryAsync_OrganiserOtherEvent_ThrowsForbidden()
    {
        await AssertAppExceptionAsync(ErrorCodes.Forbidden,
            () => Service(new FakeCurrentUser(Organiser1, Role.Organiser)).GetSummaryAsync(November(eventId: 2), CancellationToken.None));
    }

    [Fact]
    public async Task GetSummaryAsync_OrganiserWithoutEventId_ThrowsValidation()
    {
        await AssertAppExceptionAsync(ErrorCodes.ValidationFailed,
            () => Service(new FakeCurrentUser(Organiser1, Role.Organiser)).GetSummaryAsync(November(), CancellationToken.None));
    }

    [Fact]
    public async Task GetSummaryAsync_MissingEvent_ThrowsNotFound()
    {
        await AssertAppExceptionAsync(ErrorCodes.NotFound,
            () => Service(Admin).GetSummaryAsync(November(eventId: 999), CancellationToken.None));
    }

    [Fact]
    public async Task GetSummaryAsync_FromAfterTo_ThrowsValidation()
    {
        var query = new ReportQuery { From = new DateOnly(2026, 11, 2), To = new DateOnly(2026, 11, 1) };

        await AssertAppExceptionAsync(ErrorCodes.ValidationFailed,
            () => Service(Admin).GetSummaryAsync(query, CancellationToken.None));
    }

    [Fact]
    public async Task GetSummaryAsync_EmptyRange_ReturnsZerosAndNullRates()
    {
        var query = new ReportQuery { From = new DateOnly(2025, 1, 1), To = new DateOnly(2025, 1, 31) };

        var summary = await Service(Admin).GetSummaryAsync(query, CancellationToken.None);

        Assert.Empty(summary.Rows);
        Assert.Equal(new ReportKpisDto(0, null, null, null, 0, null, 0, 0), summary.Kpis);
    }

    [Fact]
    public async Task GetSummaryAsync_DefaultRange_IsLast90DaysInVietnam()
    {
        var summary = await Service(Admin).GetSummaryAsync(new ReportQuery(), CancellationToken.None);

        // 17/09–15/12 giờ VN gồm cả phiên 2 (01/12 00:30 giờ VN)
        Assert.Equal(8, summary.Kpis.TotalRegistrations);
    }

    [Fact]
    public async Task GetSummaryAsync_NewRegistrationInScope_TotalIncreasesByOne()
    {
        _db.Registrations.Add(NewRegistration(13, 3, 13, RegistrationStatus.Confirmed, "2026-10-26T02:00:00+00:00"));
        _db.SaveChanges();

        var summary = await Service(Admin).GetSummaryAsync(November(), CancellationToken.None);

        Assert.Equal(8, summary.Kpis.TotalRegistrations);
    }

    [Fact]
    public async Task GetTrendAsync_WorkedExample_CountsByVietnamDayIncludingCancelled()
    {
        var trend = await Service(Admin).GetTrendAsync(November(), CancellationToken.None);

        Assert.Equal(
            [
                new ReportTrendPointDto(new DateOnly(2026, 10, 20), 2),
                new ReportTrendPointDto(new DateOnly(2026, 10, 25), 1),
                new ReportTrendPointDto(new DateOnly(2026, 11, 1), 2),
                new ReportTrendPointDto(new DateOnly(2026, 11, 2), 2),
                new ReportTrendPointDto(new DateOnly(2026, 11, 3), 2),
            ],
            trend);
    }

    [Theory]
    [InlineData(1, RegistrationStatus.Absent, 1)]
    [InlineData(1, null, 5)]
    [InlineData(null, RegistrationStatus.Waitlisted, 1)]
    public async Task ListDetailsAsync_CellClicked_TotalCountEqualsCell(int? groupId, RegistrationStatus? status, int expected)
    {
        var page = await Service(Admin).ListDetailsAsync(
            November(groupBy: ReportGroupBy.Category), groupId, status, new PagedRequest(), CancellationToken.None);

        Assert.Equal(expected, page.TotalCount);
    }

    [Fact]
    public async Task ListDetailsAsync_AbsentOfWorkshop_ReturnsRegistrationWithParticipant()
    {
        var page = await Service(Admin).ListDetailsAsync(
            November(groupBy: ReportGroupBy.Category), 1, RegistrationStatus.Absent, new PagedRequest(), CancellationToken.None);

        var item = Assert.Single(page.Items);
        Assert.Equal((3, "AI cơ bản", "Hội thảo AI", "p3@example.com"), (item.Id, item.SessionTitle, item.EventName, item.ParticipantEmail));
    }

    [Fact]
    public async Task ExportAsync_Csv_HasBomVietnameseHeaderAndSummaryRows()
    {
        var file = await Service(Admin).ExportAsync(November(), ReportFormat.Csv, CancellationToken.None);

        Assert.Equal("sevent-report-2026-11-01-2026-11-30.csv", file.FileName);
        Assert.Equal(Encoding.UTF8.GetPreamble(), file.Content[..3]);
        var lines = Encoding.UTF8.GetString(file.Content[3..]).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(
            [
                "Nhóm,Đã xác nhận,Chờ,Đã hủy,Có mặt,Vắng,Sức chứa,Tổng lượt đăng ký,Tỷ lệ có mặt,Tỷ lệ hủy,Tỷ lệ lấp đầy,Điểm đánh giá TB,Chứng nhận đã cấp",
                "Hội thảo,0,1,1,3,1,4,5,0.75,0.1667,1,4.33,3",
                "Ngày hội việc làm,2,0,1,0,0,3,2,,0.3333,0.6667,,0",
            ],
            lines);
    }

    [Fact]
    public async Task ExportAsync_Xml_RowsMatchSummaryAndOmitNulls()
    {
        var file = await Service(Admin).ExportAsync(November(), ReportFormat.Xml, CancellationToken.None);

        var report = XDocument.Parse(Encoding.UTF8.GetString(file.Content)).Root!;
        Assert.Equal("sevent-report-2026-11-01-2026-11-30.xml", file.FileName);
        Assert.Equal(("2026-11-01", "2026-11-30", "category"),
            (report.Attribute("from")!.Value, report.Attribute("to")!.Value, report.Attribute("groupBy")!.Value));
        var rows = report.Elements("row").ToList();
        Assert.Equal(2, rows.Count);
        Assert.Equal("0.75", rows[0].Element("attendanceRate")!.Value);
        Assert.Null(rows[1].Element("attendanceRate"));
    }

    [Fact]
    public async Task ExportAsync_OrganiserCsv_OnlyContainsOwnEventSessions()
    {
        var file = await Service(new FakeCurrentUser(Organiser2, Role.Organiser))
            .ExportAsync(November(eventId: 2), ReportFormat.Csv, CancellationToken.None);

        var lines = Encoding.UTF8.GetString(file.Content[3..]).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal("Gặp nhà tuyển dụng,2,0,1,0,0,3,2,,0.3333,0.6667,,", Assert.Single(lines[1..]));
    }
}
