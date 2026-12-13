using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using SEvent.Common.Auth;
using SEvent.Common.Errors;
using SEvent.Common.Paging;
using SEvent.Dtos.Reports;
using SEvent.Entities;
using SEvent.Repositories.Reports;

namespace SEvent.Services.Reports;

public sealed class ReportService(IReportRepository reports, ICurrentUser currentUser, TimeProvider time) : IReportService
{
    // report-spec.md mục 1: giờ Việt Nam là UTC+7 cố định
    private static readonly TimeSpan VietnamOffset = TimeSpan.FromHours(7);

    // report-spec.md mục 2: mặc định 90 ngày gồm cả 2 đầu
    private const int DefaultDays = 90;

    private static readonly string[] CsvHeader =
    [
        "Nhóm", "Đã xác nhận", "Chờ", "Đã hủy", "Có mặt", "Vắng", "Sức chứa", "Tổng lượt đăng ký",
        "Tỷ lệ có mặt", "Tỷ lệ hủy", "Tỷ lệ lấp đầy", "Điểm đánh giá TB", "Chứng nhận đã cấp",
    ];

    public async Task<ReportSummaryDto> GetSummaryAsync(ReportQuery query, CancellationToken ct)
    {
        var resolved = await ResolveAsync(query, ct);
        return await BuildSummaryAsync(resolved, ct);
    }

    public async Task<IReadOnlyList<ReportTrendPointDto>> GetTrendAsync(ReportQuery query, CancellationToken ct)
    {
        var resolved = await ResolveAsync(query, ct);
        var registeredAt = await reports.ListRegisteredAtAsync(resolved.Scope, ct);

        // report-spec.md mục 4.2: đếm theo ngày registered_at giờ VN, mọi trạng thái, chỉ ngày có lượt
        // shortcut: gom ngày trong bộ nhớ vì EF không dịch được đổi múi giờ; chuyển sang GROUP BY SQL nếu dữ liệu lớn
        return registeredAt
            .GroupBy(at => DateOnly.FromDateTime(at.ToOffset(VietnamOffset).DateTime))
            .OrderBy(g => g.Key)
            .Select(g => new ReportTrendPointDto(g.Key, g.Count()))
            .ToList();
    }

    public async Task<PagedResult<ReportDetailItemDto>> ListDetailsAsync(
        ReportQuery query, int? groupId, RegistrationStatus? status, PagedRequest paging, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(paging);

        var resolved = await ResolveAsync(query, ct);
        return await reports.ListDetailsAsync(resolved.Scope, resolved.GroupBy, groupId, status, paging, ct);
    }

    public async Task<ReportFileDto> ExportAsync(ReportQuery query, ReportFormat format, CancellationToken ct)
    {
        var resolved = await ResolveAsync(query, ct);
        var summary = await BuildSummaryAsync(resolved, ct);

        // report-spec.md mục 4.4: đúng rows của #53, tên file theo from/to sau khi áp mặc định
        var name = $"sevent-report-{resolved.From:yyyy-MM-dd}-{resolved.To:yyyy-MM-dd}";
        return format == ReportFormat.Csv
            ? new ReportFileDto(ToCsv(summary.Rows), "text/csv; charset=utf-8", $"{name}.csv")
            : new ReportFileDto(ToXml(summary.Rows, resolved), "application/xml; charset=utf-8", $"{name}.xml");
    }

    private async Task<ResolvedQuery> ResolveAsync(ReportQuery query, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(query);

        var today = DateOnly.FromDateTime(time.GetUtcNow().ToOffset(VietnamOffset).DateTime);
        var to = query.To ?? today;
        var from = query.From ?? to.AddDays(-(DefaultDays - 1));
        if (from > to)
        {
            throw Invalid("from", "Ngày bắt đầu không được sau ngày kết thúc.");
        }

        // BR-04, report-spec.md mục 2: Organiser bắt buộc chọn sự kiện của mình; Admin xem toàn hệ thống
        if (!currentUser.IsAdmin && query.EventId is null)
        {
            throw Invalid("eventId", "Cần chọn sự kiện để xem thống kê.");
        }

        if (query.EventId is { } eventId)
        {
            var ownerId = await reports.FindEventOrganiserIdAsync(eventId, ct)
                ?? throw AppException.NotFound("Không tìm thấy sự kiện.");
            currentUser.EnsureOwnerOrAdmin(ownerId);
        }

        var scope = new ReportScope(
            StartOfDay(from),
            StartOfDay(to.AddDays(1)),
            query.CategoryId,
            query.EventId,
            query.SessionId,
            currentUser.IsAdmin ? null : currentUser.Id);
        var groupBy = query.GroupBy ?? (query.EventId is null ? ReportGroupBy.Category : ReportGroupBy.Session);
        return new ResolvedQuery(from, to, groupBy, scope);
    }

    private async Task<ReportSummaryDto> BuildSummaryAsync(ResolvedQuery resolved, CancellationToken ct)
    {
        var sessions = await reports.ListSessionsAsync(resolved.Scope, ct);
        var certificates = await reports.CountCertificatesAsync(sessions.Select(s => s.EventId).Distinct().ToList(), ct);

        var total = Totals.Of(sessions, certificates);
        var kpis = new ReportKpisDto(
            total.TotalRegistrations,
            total.AttendanceRate,
            total.CancellationRate,
            total.FillRate,
            total.Waitlisted,
            total.AverageRating,
            total.Absent,
            total.Certificates);

        var groups = resolved.GroupBy switch
        {
            ReportGroupBy.Category => sessions.GroupBy(s => (Id: s.CategoryId, Name: s.CategoryName)),
            ReportGroupBy.Event => sessions.GroupBy(s => (Id: s.EventId, Name: s.EventName)),
            _ => sessions.GroupBy(s => (Id: s.SessionId, Name: s.SessionTitle)),
        };

        // report-spec.md mục 4.1: theo tên A→Z; nhóm theo phiên thì theo giờ bắt đầu
        var ordered = resolved.GroupBy == ReportGroupBy.Session
            ? groups.OrderBy(g => g.Min(s => s.StartAt)).ThenBy(g => g.Key.Id)
            : groups.OrderBy(g => g.Key.Name, StringComparer.InvariantCultureIgnoreCase).ThenBy(g => g.Key.Id);

        var rows = ordered
            .Select(g =>
            {
                var t = Totals.Of(g, certificates);
                return new ReportRowDto(
                    g.Key.Id, g.Key.Name, t.Confirmed, t.Waitlisted, t.Cancelled, t.Attended, t.Absent, t.Capacity,
                    t.TotalRegistrations, t.AttendanceRate, t.CancellationRate, t.FillRate, t.AverageRating,
                    // chứng nhận gắn với sự kiện, không chia được cho phiên (chốt 07/12)
                    resolved.GroupBy == ReportGroupBy.Session ? null : t.Certificates);
            })
            .ToList();

        return new ReportSummaryDto(kpis, rows);
    }

    private static byte[] ToCsv(IReadOnlyList<ReportRowDto> rows)
    {
        var csv = new StringBuilder();
        csv.AppendJoin(',', CsvHeader).Append("\r\n");
        foreach (var r in rows)
        {
            csv.AppendJoin(',',
                CsvText(r.GroupName), Num(r.Confirmed), Num(r.Waitlisted), Num(r.Cancelled), Num(r.Attended),
                Num(r.Absent), Num(r.Capacity), Num(r.TotalRegistrations), Num(r.AttendanceRate),
                Num(r.CancellationRate), Num(r.FillRate), Num(r.AverageRating), Num(r.CertificatesIssued))
                .Append("\r\n");
        }

        // FR-AD-09: UTF-8 có BOM để Excel đọc đúng tiếng Việt
        return [.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(csv.ToString())];
    }

    private static byte[] ToXml(IReadOnlyList<ReportRowDto> rows, ResolvedQuery resolved)
    {
        // Cấu trúc chốt 10/12: mỗi dòng bảng là 1 <row>, ô null thì bỏ phần tử
        var report = new XElement("report",
            new XAttribute("from", resolved.From.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)),
            new XAttribute("to", resolved.To.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)),
            new XAttribute("groupBy", resolved.GroupBy.ToString().ToLowerInvariant()),
            rows.Select(r => new XElement("row",
                new XElement("groupId", r.GroupId),
                new XElement("groupName", r.GroupName),
                new XElement("confirmed", r.Confirmed),
                new XElement("waitlisted", r.Waitlisted),
                new XElement("cancelled", r.Cancelled),
                new XElement("attended", r.Attended),
                new XElement("absent", r.Absent),
                new XElement("capacity", r.Capacity),
                new XElement("totalRegistrations", r.TotalRegistrations),
                Optional("attendanceRate", r.AttendanceRate),
                Optional("cancellationRate", r.CancellationRate),
                Optional("fillRate", r.FillRate),
                Optional("averageRating", r.AverageRating),
                Optional("certificatesIssued", r.CertificatesIssued))));

        using var stream = new MemoryStream();
        using (var writer = XmlWriter.Create(stream, new XmlWriterSettings { Encoding = new UTF8Encoding(false), Indent = true }))
        {
            report.Save(writer);
        }

        return stream.ToArray();
    }

    private static XElement? Optional(string name, object? value) => value is null ? null : new XElement(name, value);

    private static string Num<T>(T? value) where T : struct, IFormattable =>
        value?.ToString(null, CultureInfo.InvariantCulture) ?? string.Empty;

    private static string Num<T>(T value) where T : struct, IFormattable => value.ToString(null, CultureInfo.InvariantCulture);

    private static string CsvText(string value)
    {
        // Chặn Excel coi tên nhóm là công thức (CSV injection), vì tên do Organiser nhập
        if (value.Length > 0 && value[0] is '=' or '+' or '-' or '@' or '\t' or '\r')
        {
            value = "'" + value;
        }

        return value.IndexOfAny([',', '"', '\r', '\n']) >= 0 ? $"\"{value.Replace("\"", "\"\"", StringComparison.Ordinal)}\"" : value;
    }

    private static DateTimeOffset StartOfDay(DateOnly date) => new(date.ToDateTime(TimeOnly.MinValue), VietnamOffset);

    private static AppException Invalid(string field, string message) =>
        new(ErrorCodes.ValidationFailed, message, new Dictionary<string, string[]> { [field] = [message] });

    private sealed record ResolvedQuery(DateOnly From, DateOnly To, ReportGroupBy GroupBy, ReportScope Scope);

    /// <summary>Số đếm và KPI của một tập phiên (report-spec.md mục 3); tỷ lệ tính lại từ số đếm, không lấy trung bình tỷ lệ con.</summary>
    private sealed record Totals(
        int Confirmed, int Waitlisted, int Cancelled, int Attended, int Absent, int Capacity,
        int RatingSum, int RatingCount, int Certificates)
    {
        public static Totals Of(IEnumerable<ReportSessionRow> sessions, IReadOnlyDictionary<int, int> certificates)
        {
            var list = sessions.ToList();
            return new Totals(
                list.Sum(s => s.Confirmed),
                list.Sum(s => s.Waitlisted),
                list.Sum(s => s.Cancelled),
                list.Sum(s => s.Attended),
                list.Sum(s => s.Absent),
                list.Sum(s => s.Capacity),
                list.Sum(s => s.RatingSum),
                list.Sum(s => s.RatingCount),
                // chứng nhận của các sự kiện có ≥ 1 phiên trong tập (chốt 07/12)
                list.Select(s => s.EventId).Distinct().Sum(id => certificates.GetValueOrDefault(id)));
        }

        private int All => Confirmed + Waitlisted + Cancelled + Attended + Absent;

        public int TotalRegistrations => All - Cancelled;

        public decimal? AttendanceRate => Rate(Attended, Attended + Absent, 4);

        public decimal? CancellationRate => Rate(Cancelled, All, 4);

        public decimal? FillRate => Rate(Confirmed + Attended + Absent, Capacity, 4);

        // BR-32: làm tròn 2 chữ số, chưa có đánh giá thì null
        public decimal? AverageRating => Rate(RatingSum, RatingCount, 2);

        // report-spec.md mục 3: làm tròn nửa xa số 0 như ROUND của SQL Server
        private static decimal? Rate(int numerator, int denominator, int digits) =>
            denominator == 0 ? null : Math.Round((decimal)numerator / denominator, digits, MidpointRounding.AwayFromZero);
    }
}
