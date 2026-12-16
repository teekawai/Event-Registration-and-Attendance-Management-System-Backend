using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using SEvent.Common.Auth;
using SEvent.Common.Codes;
using SEvent.Common.Errors;
using SEvent.Dtos.Xml;
using SEvent.Entities;
using SEvent.Repositories.Xml;

namespace SEvent.Services.Xml;

public sealed class RegistrationXmlService(IXmlRepository xml, ICurrentUser currentUser, TimeProvider time)
    : IRegistrationXmlService
{
    // BR-56
    public const long MaxFileBytes = 2 * 1024 * 1024;

    /// <summary>
    /// Giới hạn cả request multipart (file + boundary/header của form): Kestrel dừng nhận khi vượt,
    /// không đọc hết ~30 MB mặc định rồi mới kiểm <see cref="MaxFileBytes"/> (#184).
    /// </summary>
    public const long MaxRequestBytes = MaxFileBytes + (64 * 1024);
    public const int MaxRows = 2000;

    public const string ImportNote = "Nhập từ file XML";

    private const string DateTimeFormat = "yyyy-MM-dd'T'HH:mm:ss.FFFFFFFzzz";

    // Thông báo tiếng Việt theo trường (NFR-05: không trả thông báo kỹ thuật của bộ kiểm tra XSD)
    private static readonly Dictionary<string, string> FieldMessages = new()
    {
        ["email"] = "Email không hợp lệ (tối đa 255 ký tự).",
        ["fullName"] = "Họ tên từ 2 đến 100 ký tự.",
        ["phone"] = "Số điện thoại gồm 9–15 chữ số, có thể có dấu + ở đầu.",
        ["categoryName"] = "Tên loại sự kiện từ 1 đến 100 ký tự.",
        ["eventId"] = "eventId phải là số nguyên từ 1 đến 2147483647.",
        ["sessionId"] = "sessionId phải là số nguyên từ 1 đến 2147483647.",
        ["sessionStartAt"] = "Thời gian theo ISO 8601 có múi giờ, ví dụ 2026-12-20T08:00:00+07:00.",
        ["status"] = "Trạng thái chỉ nhận Confirmed, Waitlisted, Cancelled, Attended, Absent.",
        ["exportedAt"] = "exportedAt theo ISO 8601 có múi giờ.",
        ["registration"] = "Thiếu hoặc sai thứ tự phần tử; thứ tự đúng: email, fullName, phone (không bắt buộc), categoryName, eventId, sessionId, sessionStartAt, status.",
        ["registrations"] = "Gốc phải là <registrations eventId=\"…\" exportedAt=\"…\"> chỉ chứa các phần tử <registration>.",
    };

    public XmlFileDto GetSchema() =>
        new(RegistrationXmlSchema.Bytes, "application/xml; charset=utf-8", "registrations.xsd");

    public async Task<XmlFileDto> ExportAsync(int eventId, CancellationToken ct)
    {
        var ev = await FindOwnedEventAsync(eventId, ct);
        var rows = await xml.ListExportRowsAsync(eventId, ct);

        // BR-50, BR-51: mọi lượt, mọi trạng thái; file hợp lệ với chính registrations.xsd
        var root = new XElement("registrations",
            new XAttribute("eventId", eventId),
            new XAttribute("exportedAt", Format(time.GetUtcNow())),
            rows.Select(r => new XElement("registration",
                new XElement("email", r.Email),
                new XElement("fullName", r.FullName),
                r.Phone is null ? null : new XElement("phone", r.Phone),
                new XElement("categoryName", ev.CategoryName),
                new XElement("eventId", eventId),
                new XElement("sessionId", r.SessionId),
                new XElement("sessionStartAt", Format(r.SessionStartAt)),
                new XElement("status", r.Status.ToString()))));

        using var stream = new MemoryStream();
        using (var writer = XmlWriter.Create(stream, new XmlWriterSettings { Encoding = new UTF8Encoding(false), Indent = true }))
        {
            new XDocument(new XDeclaration("1.0", "utf-8", null), root).Save(writer);
        }

        return new XmlFileDto(stream.ToArray(), "application/xml; charset=utf-8", $"registrations-event-{eventId}.xml");
    }

    public async Task<XmlImportResultDto> ImportAsync(int eventId, Stream file, long length, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(file);

        var ev = await FindOwnedEventAsync(eventId, ct);

        // BR-56: quá kích thước → 1 lỗi cả file
        if (length > MaxFileBytes)
        {
            throw FileTooLarge();
        }

        // BR-52 bước 1: cú pháp + XSD, gom mọi lỗi
        var rows = ReadAndValidateSchema(file);

        // BR-52 bước 2 (lần 1, chưa khóa): báo lỗi nghiệp vụ sớm, trước khi tốn thời gian hash mã kích hoạt
        var emails = rows.Select(r => r.Email).Distinct().ToList();
        await ValidateAsync(ev, rows, await xml.ListSessionsAsync(eventId, ct), emails, ct);

        // BR-08: sinh mã + hash BCrypt cho email mới ngoài transaction (work factor thấp, xem ActivationCodeHasher), để không giữ khóa phiên lâu
        var prepared = await PrepareAccountsAsync(emails, ct);

        return await xml.InTransactionAsync(
            async () =>
            {
                // Lần 2, đã khóa phiên: số chỗ và tài khoản không đổi giữa lúc kiểm tra và lúc ghi
                var (users, accepted) = await ValidateAsync(ev, rows, await xml.LockSessionsAsync(eventId, ct), emails, ct);
                return await SaveAsync(accepted, users, prepared, ct);
            },
            ct);
    }

    /// <summary>
    /// BR-52 bước 2: kiểm tra nghiệp vụ trên toàn file, có lỗi thì ném <c>400 XML_INVALID</c>;
    /// trả tài khoản đã có theo email và các dòng sẽ ghi.
    /// </summary>
    private async Task<(Dictionary<string, XmlUserInfo> Users, List<ImportRow> Accepted)> ValidateAsync(
        XmlEventInfo ev, List<ImportRow> rows, List<XmlSessionInfo> sessions, List<string> emails, CancellationToken ct)
    {
        var users = (await xml.FindUsersAsync(emails, ct)).ToDictionary(u => u.Email);
        var active = await xml.ListActiveRegistrationsAsync(users.Values.Select(u => u.Id).ToList(), ct);

        var (errors, accepted) = ValidateBusiness(ev, rows, sessions.ToDictionary(s => s.Id), users, active);
        if (errors.Count > 0)
        {
            throw Invalid("Business", errors);
        }

        return (users, accepted);
    }

    /// <summary>Mã kích hoạt (nguyên văn + hash) cho các email chưa có tài khoản, hash song song.</summary>
    private async Task<Dictionary<string, (string Code, string Hash)>> PrepareAccountsAsync(List<string> emails, CancellationToken ct)
    {
        var known = (await xml.FindUsersAsync(emails, ct)).Select(u => u.Email).ToHashSet();
        var result = new System.Collections.Concurrent.ConcurrentDictionary<string, (string Code, string Hash)>();
        await Parallel.ForEachAsync(
            emails.Where(e => !known.Contains(e)),
            ct,
            (email, _) =>
            {
                var code = CodeGenerator.Generate();
                result[email] = (code, ActivationCodeHasher.Hash(code));
                return ValueTask.CompletedTask;
            });
        return new Dictionary<string, (string Code, string Hash)>(result);
    }

    private static List<ImportRow> ReadAndValidateSchema(Stream file)
    {
        var errors = new List<XmlErrorDto>();
        var settings = new XmlReaderSettings
        {
            // BR-56: chặn DTD và external entity (XXE); không resolver nào được dùng để tải file ngoài
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null,
            ValidationType = ValidationType.Schema,
            Schemas = RegistrationXmlSchema.SchemaSet,
            MaxCharactersInDocument = MaxFileBytes * 2,
        };
        settings.ValidationEventHandler += (sender, e) =>
        {
            var field = (sender as XmlReader)?.LocalName;
            var message = field is not null && FieldMessages.TryGetValue(field, out var text) ? text : "Không đúng định dạng registrations.xsd.";
            errors.Add(new XmlErrorDto(e.Exception.LineNumber, e.Exception.LinePosition, 0, string.IsNullOrEmpty(field) ? null : field, message));
        };

        XDocument document;
        try
        {
            using var reader = XmlReader.Create(file, settings);
            document = XDocument.Load(reader, LoadOptions.SetLineInfo);
        }
        catch (XmlException ex)
        {
            // FR-OR-14 2a: không phải XML (hoặc có DTD) → 1 lỗi dòng 0
            throw Invalid("Schema", [FileError(
                $"File không phải XML hợp lệ hoặc có DTD/external entity (không được phép) – vị trí dòng {ex.LineNumber}, cột {ex.LinePosition}.")]);
        }

        var elements = document.Root?.Name == "registrations"
            ? document.Root.Elements("registration").ToList()
            : [];

        // BR-56: quá số dòng → 1 lỗi cả file
        if (elements.Count > MaxRows)
        {
            throw Invalid("Schema", [FileError($"File có {elements.Count} dòng <registration>, tối đa {MaxRows}.")]);
        }

        if (errors.Count > 0)
        {
            // Gắn số thứ tự dòng <registration> theo vị trí lỗi trong file
            var starts = elements.Select(e => ((IXmlLineInfo)e).LineNumber).ToList();
            throw Invalid("Schema", errors
                .Select(e => e with { Row = starts.Count(line => line <= e.Line) })
                .ToList());
        }

        var rootEventId = int.Parse(document.Root!.Attribute("eventId")!.Value, CultureInfo.InvariantCulture);
        return elements.Select((e, i) => new ImportRow(
                i + 1,
                ((IXmlLineInfo)e).LineNumber,
                rootEventId,
                // BR-01: email so chữ thường
                e.Element("email")!.Value.Trim().ToLowerInvariant(),
                e.Element("fullName")!.Value.Trim(),
                e.Element("phone")?.Value.Trim(),
                e.Element("categoryName")!.Value.Trim(),
                int.Parse(e.Element("eventId")!.Value, CultureInfo.InvariantCulture),
                int.Parse(e.Element("sessionId")!.Value, CultureInfo.InvariantCulture),
                DateTimeOffset.Parse(e.Element("sessionStartAt")!.Value, CultureInfo.InvariantCulture),
                Enum.Parse<RegistrationStatus>(e.Element("status")!.Value)))
            .ToList();
    }

    /// <summary>Lỗi nghiệp vụ và các dòng hợp lệ với trạng thái sẽ ghi (Waitlisted có thể thành Confirmed).</summary>
    private (List<XmlErrorDto> Errors, List<ImportRow> Accepted) ValidateBusiness(
        XmlEventInfo ev,
        List<ImportRow> rows,
        Dictionary<int, XmlSessionInfo> sessions,
        Dictionary<string, XmlUserInfo> users,
        List<XmlActiveRegistration> active)
    {
        var errors = new List<XmlErrorDto>();
        var now = time.GetUtcNow();

        // BR-55: sự kiện phải ở Published hoặc RegistrationClosed (không xét hạn đăng ký)
        if (ev.Status is not (EventStatus.Published or EventStatus.RegistrationClosed))
        {
            errors.Add(FileError("Sự kiện phải ở trạng thái Published hoặc RegistrationClosed mới nhập được."));
        }

        // BR-53: eventId của gốc trùng sự kiện đang nhập
        if (rows.Count > 0 && rows[0].RootEventId != ev.Id)
        {
            errors.Add(new XmlErrorDto(1, 0, 0, "eventId", $"eventId của file ({rows[0].RootEventId}) khác sự kiện đang nhập ({ev.Id})."));
        }

        // Các dòng hợp lệ phía trên trong cùng file (BR-55), coi như đã có trong DB
        var accepted = new List<ImportRow>();
        var seatsUsed = new Dictionary<int, int>();

        foreach (var row in rows)
        {
            var before = errors.Count;
            void Error(string field, string message) => errors.Add(new XmlErrorDto(row.Line, 0, row.Row, field, message));

            // BR-53: eventId, sessionId thuộc sự kiện, categoryName và sessionStartAt khớp DB
            if (row.EventId != ev.Id)
            {
                Error("eventId", $"eventId {row.EventId} khác sự kiện đang nhập ({ev.Id}).");
            }

            if (!sessions.TryGetValue(row.SessionId, out var session))
            {
                Error("sessionId", $"Phiên {row.SessionId} không thuộc sự kiện này.");
            }
            else if (row.SessionStartAt != session.StartAt)
            {
                Error("sessionStartAt", "Giờ bắt đầu không khớp với phiên trong hệ thống.");
            }

            if (!string.Equals(row.CategoryName, ev.CategoryName, StringComparison.OrdinalIgnoreCase))
            {
                Error("categoryName", $"Loại sự kiện \"{row.CategoryName}\" không khớp với \"{ev.CategoryName}\".");
            }

            // BR-54: chỉ nhập Confirmed hoặc Waitlisted
            if (row.Status is not (RegistrationStatus.Confirmed or RegistrationStatus.Waitlisted))
            {
                Error("status", "Khi nhập, trạng thái chỉ được là Confirmed hoặc Waitlisted.");
            }

            // BR-54, A1: email của Admin/Organiser là lỗi
            users.TryGetValue(row.Email, out var user);
            if (user is not null && user.Roles.Any(r => r is Role.Admin or Role.Organiser))
            {
                Error("email", "Email thuộc tài khoản Admin hoặc Organiser, không nhập làm người tham gia được.");
            }

            if (session is not null)
            {
                // BR-55: phiên chưa bắt đầu
                if (session.StartAt <= now)
                {
                    Error("sessionId", "Phiên đã bắt đầu, không nhập thêm được.");
                }

                // BR-22 mục 3: chưa có lượt còn hiệu lực ở phiên này (DB và các dòng phía trên)
                if ((user is not null && active.Any(a => a.ParticipantId == user.Id && a.SessionId == session.Id))
                    || accepted.Any(a => a.Email == row.Email && a.SessionId == session.Id))
                {
                    Error("email", "Người này đã có lượt đăng ký còn hiệu lực ở phiên này.");
                }
                else if ((user is not null && active.Any(a => a.ParticipantId == user.Id
                            && a.SessionId != session.Id
                            && a.Status is RegistrationStatus.Confirmed or RegistrationStatus.Waitlisted
                            && Overlaps(a.StartAt, a.EndAt, session)))
                    || accepted.Any(a => a.Email == row.Email && a.SessionId != session.Id
                            && Overlaps(sessions[a.SessionId].StartAt, sessions[a.SessionId].EndAt, session)))
                {
                    // BR-22 mục 4: không trùng giờ với lượt Confirmed/Waitlisted ở phiên khác
                    Error("sessionId", "Người này đã có lượt đăng ký ở phiên khác trùng giờ.");
                }

                // BR-55, BR-22 mục 5: dòng Confirmed làm phiên vượt sức chứa là lỗi
                if (row.Status == RegistrationStatus.Confirmed
                    && session.Taken + seatsUsed.GetValueOrDefault(session.Id) >= session.Capacity)
                {
                    Error("status", $"Phiên đã đủ {session.Capacity} chỗ, không nhập thêm lượt Confirmed được.");
                }
            }

            if (errors.Count == before)
            {
                accepted.Add(row);
                if (row.Status == RegistrationStatus.Confirmed)
                {
                    seatsUsed[row.SessionId] = seatsUsed.GetValueOrDefault(row.SessionId) + 1;
                }
            }
        }

        // BR-22 mục 5 (chốt 10/12), lượt 2: sau khi trừ mọi dòng Confirmed trong file (BR-55 ở lượt 1),
        // các dòng Waitlisted lấp chỗ còn lại theo thứ tự trong file và được ghi Confirmed.
        // Chạy sau để dòng Waitlisted không chiếm chỗ của dòng Confirmed bên dưới.
        var free = sessions.Values.ToDictionary(s => s.Id, s => s.Capacity - s.Taken - seatsUsed.GetValueOrDefault(s.Id));
        for (var i = 0; i < accepted.Count; i++)
        {
            if (accepted[i].Status == RegistrationStatus.Waitlisted && free.GetValueOrDefault(accepted[i].SessionId) > 0)
            {
                free[accepted[i].SessionId]--;
                accepted[i] = accepted[i] with { Status = RegistrationStatus.Confirmed };
            }
        }

        return (errors, accepted);
    }

    private async Task<XmlImportResultDto> SaveAsync(
        List<ImportRow> rows,
        Dictionary<string, XmlUserInfo> users,
        Dictionary<string, (string Code, string Hash)> prepared,
        CancellationToken ct)
    {
        var now = time.GetUtcNow();
        var created = new Dictionary<string, User>();
        var codes = new List<XmlActivationCodeDto>();
        var registrationCodes = await NewCodesAsync(rows.Count, ct);

        foreach (var (row, index) in rows.Select((r, i) => (r, i)))
        {
            var registration = new Registration
            {
                Code = registrationCodes[index],
                SessionId = row.SessionId,
                Status = row.Status,
                Source = RegistrationSource.XmlImport,
                // Giữ thứ tự dòng trong file cho danh sách chờ (BR-23 xếp theo registered_at)
                RegisteredAt = now.AddTicks(row.Row * 10),
                UpdatedAt = now,
            };

            if (users.TryGetValue(row.Email, out var existing))
            {
                // BR-54: tài khoản cá nhân đã có thì dùng lại, không sửa hồ sơ
                registration.ParticipantId = existing.Id;
            }
            else
            {
                if (!created.TryGetValue(row.Email, out var user))
                {
                    // BR-54, BR-08: tài khoản cá nhân chưa kích hoạt, trả mã kích hoạt một lần (mã đã hash sẵn ngoài transaction)
                    var (code, hash) = prepared[row.Email];
                    user = new User
                    {
                        Email = row.Email,
                        FullName = row.FullName,
                        Phone = string.IsNullOrEmpty(row.Phone) ? null : row.Phone,
                        ActivationCodeHash = hash,
                        CreatedAt = now,
                    };
                    user.Roles.Add(new UserRole { Role = Role.Participant });
                    xml.AddUser(user);
                    created[row.Email] = user;
                    codes.Add(new XmlActivationCodeDto(row.Email, code));
                }

                registration.Participant = user;
            }

            // BR-27: lịch sử lúc tạo, người nhập là người thao tác
            registration.StatusHistory.Add(new RegistrationStatusHistory
            {
                FromStatus = null,
                ToStatus = row.Status,
                ChangedById = currentUser.Id,
                ChangedAt = now,
                Note = ImportNote,
            });
            xml.AddRegistration(registration);
        }

        await xml.SaveChangesAsync(ct);
        return new XmlImportResultDto(rows.Count, created.Count, codes);
    }

    private async Task<List<string>> NewCodesAsync(int count, CancellationToken ct)
    {
        // BR-26: mã duy nhất toàn hệ thống, kể cả trong cùng file; sinh đủ cho cả file, kiểm tra trùng DB bằng 1 query,
        // chỉ sinh lại các mã bị trùng (rất hiếm với 32^8 tổ hợp)
        var codes = new HashSet<string>();
        while (codes.Count < count)
        {
            var batch = new HashSet<string>();
            while (batch.Count < count - codes.Count)
            {
                var code = CodeGenerator.Generate();
                if (!codes.Contains(code))
                {
                    batch.Add(code);
                }
            }

            batch.ExceptWith(await xml.FindExistingCodesAsync(batch, ct));
            codes.UnionWith(batch);
        }

        return [.. codes];
    }

    private async Task<XmlEventInfo> FindOwnedEventAsync(int eventId, CancellationToken ct)
    {
        var ev = await xml.FindEventAsync(eventId, ct) ?? throw AppException.NotFound("Không tìm thấy sự kiện.");

        // BR-04: Organiser chủ sự kiện hoặc Admin
        currentUser.EnsureOwnerOrAdmin(ev.OrganiserId);
        return ev;
    }

    private static bool Overlaps(DateTimeOffset startAt, DateTimeOffset endAt, XmlSessionInfo session) =>
        // BR-19: [a, b) và [c, d) trùng khi a < d và c < b
        startAt < session.EndAt && session.StartAt < endAt;

    private static string Format(DateTimeOffset value) =>
        value.ToUniversalTime().ToString(DateTimeFormat, CultureInfo.InvariantCulture);

    private static XmlErrorDto FileError(string message) => new(0, 0, 0, null, message);

    /// <summary>BR-56: file quá 2 MB → <c>400 XML_INVALID</c>, 1 lỗi cả file (FR-OR-14 2a).</summary>
    public static AppException FileTooLarge() => Invalid("Schema", [FileError("File vượt quá 2 MB.")]);

    /// <summary>
    /// BR-52: <c>400 XML_INVALID</c>, không ghi gì. <c>errors</c> theo quy ước contract (key <c>rows[n].field</c>, <c>file</c>),
    /// thêm <c>stage</c> (<c>Schema</c>/<c>Business</c>) và <c>xmlErrors</c> có dòng/cột cho bảng lỗi của FE.
    /// </summary>
    private static AppException Invalid(string stage, IReadOnlyList<XmlErrorDto> errors)
    {
        var byField = errors
            .GroupBy(e => e.Row == 0 ? (e.Field is null ? "file" : e.Field) : $"rows[{e.Row}].{e.Field ?? "registration"}")
            .ToDictionary(
                g => g.Key,
                g => g.Select(e => e.Line > 0 ? $"Dòng {e.Line}: {e.Message}" : e.Message).ToArray());

        var title = stage == "Schema"
            ? "File XML không đúng định dạng, không có dòng nào được nhập."
            : "File XML có dòng không hợp lệ, không có dòng nào được nhập.";
        return new AppException(ErrorCodes.XmlInvalid, title, byField)
        {
            Extra = new Dictionary<string, object?> { ["stage"] = stage, ["xmlErrors"] = errors },
        };
    }

    private sealed record ImportRow(
        int Row,
        int Line,
        int RootEventId,
        string Email,
        string FullName,
        string? Phone,
        string CategoryName,
        int EventId,
        int SessionId,
        DateTimeOffset SessionStartAt,
        RegistrationStatus Status);
}
