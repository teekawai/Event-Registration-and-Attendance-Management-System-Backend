using System.Globalization;
using System.Text;
using Microsoft.EntityFrameworkCore;
using SEvent.Common.Codes;
using SEvent.Entities;

namespace SEvent.Models.Seed;

/// <summary>
/// NFR-08: nạp dữ liệu demo vào DB trống. Chạy bằng <c>dotnet run -- --seed</c>.
/// Ngày tháng tính theo thời điểm chạy để luôn có sự kiện đã qua và sắp tới; số ngẫu nhiên có seed cố định nên mỗi lần chạy ra cùng một bộ dữ liệu.
/// Mật khẩu mọi tài khoản demo đọc từ cấu hình <c>Seed:DemoPassword</c>, không commit vào repo.
/// </summary>
public sealed partial class DemoSeeder(AppDbContext db, TimeProvider time, IConfiguration configuration, ILogger<DemoSeeder> logger)
{
    public const string PasswordKey = "Seed:DemoPassword";

    // Giờ Việt Nam (api-contract.md mục 1.3)
    private static readonly TimeSpan Vn = TimeSpan.FromHours(7);

    private readonly Random _random = new(20261208);

    // Riêng cho số điện thoại để không làm đổi chuỗi ngẫu nhiên của lượt đăng ký
    private readonly Random _phoneRandom = new(20261216);
    private readonly HashSet<string> _phones = [];
    private readonly HashSet<string> _emails = [];
    private readonly HashSet<string> _codes = [];

    /// <summary>Trả <c>false</c> nếu DB đã có dữ liệu (không ghi gì).</summary>
    public async Task<bool> SeedAsync(CancellationToken ct)
    {
        if (await db.Users.AnyAsync(ct) || await db.Events.AnyAsync(ct))
        {
            LogSkipped(logger);
            return false;
        }

        var password = configuration[PasswordKey];
        // BR-05: 8–64 ký tự, có ít nhất 1 chữ cái và 1 chữ số
        if (password is not { Length: >= 8 and <= 64 } || !password.Any(char.IsLetter) || !password.Any(char.IsDigit))
        {
            throw new InvalidOperationException($"Thiếu hoặc sai cấu hình {PasswordKey} (8–64 ký tự, có chữ cái và chữ số, BR-05).");
        }

        var now = time.GetUtcNow();
        // Mốc 00:00 giờ VN hôm nay, lưu UTC
        var today = new DateTimeOffset(now.ToOffset(Vn).Date, Vn).ToUniversalTime();
        var hash = BCrypt.Net.BCrypt.HashPassword(password);

        await using var transaction = await db.Database.BeginTransactionAsync(ct);

        var accounts = CreateAccounts(hash, today.AddDays(-120));
        var categories = CreateCategories(today.AddDays(-120));
        var venues = CreateVenues(today.AddDays(-120));
        await db.SaveChangesAsync(ct);

        for (var i = 0; i < Plans.Length; i++)
        {
            var plan = Plans[i];
            var organiser = accounts.Organisers[plan.Organiser];
            var ev = CreateEvent(plan, today, categories[plan.Category], organiser, accounts.Admin, now);
            CreateSessions(ev, plan, venues[plan.Venue], accounts.Speakers, i);
            var staff = accounts.Staff[i % accounts.Staff.Count];
            db.EventStaff.Add(new EventStaff { Event = ev, User = staff });
            if (plan.Status != EventStatus.Draft)
            {
                CreateRegistrations(ev, plan, accounts.Participants, organiser, staff, now);
            }

            await db.SaveChangesAsync(ct);
        }

        await transaction.CommitAsync(ct);
        var events = await db.Events.CountAsync(ct);
        var sessions = await db.Sessions.CountAsync(ct);
        var registrations = await db.Registrations.CountAsync(ct);
        LogSeeded(logger, events, sessions, registrations);
        return true;
    }

    private Accounts CreateAccounts(string hash, DateTimeOffset createdAt)
    {
        User NewUser(string email, string name, string? organization, params Role[] roles)
        {
            _emails.Add(email);
            var user = new User
            {
                Email = email,
                FullName = name,
                Phone = NewPhone(),
                Organization = organization,
                PasswordHash = hash,
                CreatedAt = createdAt,
            };
            foreach (var role in roles)
            {
                user.Roles.Add(new UserRole { Role = role });
            }

            db.Users.Add(user);
            return user;
        }

        var admins = Admins.Select(p => NewUser(p.Email, p.FullName, p.Organization, Role.Admin)).ToList();
        var organisers = Organisers.Select(p => NewUser(p.Email, p.FullName, p.Organization, Role.Organiser)).ToList();

        // BR-07: Staff/Speaker là tài khoản cá nhân, có thêm role Participant
        var staff = StaffMembers.Select(p => NewUser(p.Email, p.FullName, p.Organization, Role.Participant, Role.Staff)).ToList();
        var speakers = Speakers.Select(p => NewUser(p.Email, p.FullName, p.Organization, Role.Participant, Role.Speaker)).ToList();

        var participants = new List<User>();
        for (var i = 0; i < ParticipantNames.Length; i++)
        {
            var email = i < NamedParticipantCount ? NameEmail(ParticipantNames[i], i) : $"participant{i + 1:D2}@example.com";
            participants.Add(NewUser(email, ParticipantNames[i], null, Role.Participant));
        }

        return new Accounts(admins[0], organisers, staff, speakers, participants);
    }

    private string NameEmail(string fullName, int index)
    {
        // BR-01: email chữ thường; ghép từ họ tên không dấu theo vài kiểu hay gặp
        var parts = fullName.Split(' ').Select(ToAscii).ToArray();
        var given = parts[^1];
        var rest = string.Concat(parts[..^1]);
        var initials = string.Concat(parts[..^1].Select(p => p[0]));
        var year = 98 + (index % 9);
        var local = (index % 4) switch
        {
            0 => $"{given}.{rest}",
            1 => $"{rest}{given}{year % 100:D2}",
            2 => $"{given}{initials}",
            _ => $"{parts[0]}.{given}",
        };

        var domain = EmailDomains[index % EmailDomains.Length];
        var email = $"{local}@{domain}";
        for (var n = 2; !_emails.Add(email); n++)
        {
            email = $"{local}{n}@{domain}";
        }

        return email;
    }

    private static string ToAscii(string value)
    {
        var builder = new StringBuilder();
        foreach (var c in value.Replace('đ', 'd').Replace('Đ', 'D').Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
            {
                builder.Append(char.ToLowerInvariant(c));
            }
        }

        return builder.ToString();
    }

    private string NewPhone()
    {
        // BR-06: 10 chữ số, đầu số di động Việt Nam
        string phone;
        do
        {
            phone = PhonePrefixes[_phoneRandom.Next(PhonePrefixes.Length)] + _phoneRandom.Next(0, 10_000_000).ToString("D7", CultureInfo.InvariantCulture);
        }
        while (!_phones.Add(phone));

        return phone;
    }

    private List<Category> CreateCategories(DateTimeOffset createdAt)
    {
        var categories = CategorySeeds
            .Select(c => new Category { Name = c.Name, Description = c.Description, CreatedAt = createdAt, UpdatedAt = createdAt })
            .ToList();
        db.Categories.AddRange(categories);
        return categories;
    }

    private List<Venue> CreateVenues(DateTimeOffset createdAt)
    {
        var venues = VenueSeeds
            .Select(v => new Venue { Name = v.Name, Address = v.Address, Capacity = v.Capacity, CreatedAt = createdAt, UpdatedAt = createdAt })
            .ToList();
        db.Venues.AddRange(venues);
        return venues;
    }

    private Event CreateEvent(EventPlan plan, DateTimeOffset today, Category category, User organiser, User admin, DateTimeOffset now)
    {
        // 08:00–17:00 giờ VN; hạn đăng ký 2 ngày trước (BR-10)
        var startAt = today.AddDays(plan.DayOffset).AddHours(8);
        var createdAt = startAt.AddDays(-30);
        var ev = new Event
        {
            Name = plan.Name,
            Description = plan.Description,
            Category = category,
            Organiser = organiser,
            StartAt = startAt,
            EndAt = startAt.AddHours(9),
            RegistrationDeadline = startAt.AddDays(-2),
            Status = plan.Status,
            CreatedAt = createdAt,
            UpdatedAt = createdAt,
        };
        db.Events.Add(ev);

        // BR-14: lịch sử từ lúc tạo, theo đúng sơ đồ trạng thái
        void History(EventStatus? from, EventStatus to, User by, DateTimeOffset at, string? note = null) =>
            ev.StatusHistory.Add(new EventStatusHistory { FromStatus = from, ToStatus = to, ChangedBy = by, ChangedAt = at, Note = note });

        History(null, EventStatus.Draft, admin, createdAt);
        if (plan.Status == EventStatus.Draft)
        {
            return ev;
        }

        History(EventStatus.Draft, EventStatus.Published, organiser, createdAt.AddDays(1));
        if (plan.Status == EventStatus.Cancelled)
        {
            History(EventStatus.Published, EventStatus.Cancelled, organiser, Min(startAt.AddDays(-5), now), "Diễn giả chính bận đột xuất");
            return ev;
        }

        if (plan.Status is EventStatus.RegistrationClosed or EventStatus.Completed)
        {
            History(EventStatus.Published, EventStatus.RegistrationClosed, organiser, Min(ev.RegistrationDeadline, now));
        }

        if (plan.Status == EventStatus.Completed)
        {
            History(EventStatus.RegistrationClosed, EventStatus.Completed, organiser, ev.EndAt.AddHours(2));
        }

        return ev;
    }

    private static void CreateSessions(Event ev, EventPlan plan, Venue venue, List<User> speakers, int index)
    {
        // 3 phiên nối nhau cùng địa điểm, không trùng giờ (BR-18, BR-19); sự kiện ở các ngày khác nhau nên không trùng địa điểm
        (int Hour, int Hours, int Capacity)[] slots =
        [
            (0, 2, 60),
            (2, 3, index % 2 == 0 ? 12 : 20),
            (6, 3, 40),
        ];

        for (var s = 0; s < slots.Length; s++)
        {
            var slot = slots[s];
            var session = new Session
            {
                Title = plan.Sessions[s],
                Event = ev,
                Venue = venue,
                StartAt = ev.StartAt.AddHours(slot.Hour),
                EndAt = ev.StartAt.AddHours(slot.Hour + slot.Hours),
                Capacity = slot.Capacity,
                CreatedAt = ev.CreatedAt,
                UpdatedAt = ev.CreatedAt,
            };
            session.Speakers.Add(new SessionSpeaker { User = speakers[(index + slot.Hour) % speakers.Count] });
            ev.Sessions.Add(session);
        }
    }

    private void CreateRegistrations(
        Event ev, EventPlan plan, List<User> participants, User organiser, User staff, DateTimeOffset now)
    {
        // Lượt đăng ký nằm trước hạn đăng ký, trước hiện tại và trước lúc sự kiện bị hủy
        var cancelledAt = ev.StatusHistory.SingleOrDefault(h => h.ToStatus == EventStatus.Cancelled)?.ChangedAt;
        var openedAt = ev.CreatedAt.AddDays(1);
        var closesAt = Min(Min(ev.RegistrationDeadline, now), cancelledAt ?? now).AddHours(-1);
        var certified = new HashSet<User>();

        foreach (var session in ev.Sessions)
        {
            // Phiên thực hành ít chỗ nên luôn có danh sách chờ
            var count = session.Capacity < 30 ? session.Capacity + 6 : _random.Next(18, 32);
            var people = participants.OrderBy(_ => _random.Next()).Take(count).ToList();
            var step = (closesAt - openedAt) / (people.Count + 1);

            var active = new List<Registration>();
            for (var i = 0; i < people.Count; i++)
            {
                var at = openedAt + (step * (i + 1));
                var registration = Register(session, people[i], at, active);

                // ~1/8 tự hủy ngay sau đó (BR-25); hủy lượt Confirmed thì đẩy người chờ (BR-23)
                if (_random.Next(8) == 0)
                {
                    Cancel(registration, people[i], at.AddMinutes(30), note: null);
                    active.Remove(registration);
                    Promote(session, active, at.AddMinutes(30));
                }
            }

            if (cancelledAt is not null)
            {
                // BR-16: hủy sự kiện → mọi lượt còn hiệu lực bị hủy, người đổi = người hủy sự kiện
                foreach (var registration in active)
                {
                    Cancel(registration, organiser, cancelledAt!.Value, "Sự kiện bị hủy");
                }
            }
            else if (plan.Status == EventStatus.Completed)
            {
                foreach (var registration in active.Where(r => r.Status == RegistrationStatus.Confirmed))
                {
                    if (_random.Next(100) < 78)
                    {
                        // BR-28: check-in trong cửa sổ 30 phút trước giờ bắt đầu đến giờ kết thúc
                        var checkIn = session.StartAt.AddMinutes(_random.Next(-30, 25));
                        registration.CheckInAt = checkIn;
                        Change(registration, RegistrationStatus.Attended, staff, checkIn, null);
                        AddFeedback(registration, session);
                        certified.Add(registration.Participant);
                    }
                    else
                    {
                        // BR-29: chốt điểm danh sau giờ kết thúc
                        Change(registration, RegistrationStatus.Absent, staff, session.EndAt.AddMinutes(15), null);
                    }
                }
            }
        }

        if (plan.IssueCertificates)
        {
            // BR-34, BR-35: người có ≥ 1 lượt Attended, cấp 1 ngày sau khi kết thúc
            foreach (var participant in certified)
            {
                db.Certificates.Add(new Certificate { Event = ev, Participant = participant, IssuedAt = ev.EndAt.AddDays(1) });
            }
        }
    }

    private Registration Register(Session session, User participant, DateTimeOffset at, List<Registration> active)
    {
        // BR-22 mục 5
        var occupied = active.Count(r => r.Status == RegistrationStatus.Confirmed);
        var status = occupied < session.Capacity ? RegistrationStatus.Confirmed : RegistrationStatus.Waitlisted;
        var registration = new Registration
        {
            Code = NewCode(),
            Session = session,
            Participant = participant,
            Status = status,
            Source = RegistrationSource.Web,
            RegisteredAt = at,
            UpdatedAt = at,
        };
        registration.StatusHistory.Add(new RegistrationStatusHistory { ToStatus = status, ChangedBy = participant, ChangedAt = at });
        session.Registrations.Add(registration);
        active.Add(registration);
        return registration;
    }

    private static void Cancel(Registration registration, User by, DateTimeOffset at, string? note) =>
        Change(registration, RegistrationStatus.Cancelled, by, at, note);

    private static void Promote(Session session, List<Registration> active, DateTimeOffset at)
    {
        while (active.Count(r => r.Status == RegistrationStatus.Confirmed) < session.Capacity
            && active.FirstOrDefault(r => r.Status == RegistrationStatus.Waitlisted) is { } next)
        {
            // BR-23: người đổi = hệ thống
            Change(next, RegistrationStatus.Confirmed, null, at, "Tự động xác nhận từ danh sách chờ");
        }
    }

    private static void Change(Registration registration, RegistrationStatus to, User? by, DateTimeOffset at, string? note)
    {
        // BR-27
        registration.StatusHistory.Add(new RegistrationStatusHistory
        {
            FromStatus = registration.Status,
            ToStatus = to,
            ChangedBy = by,
            ChangedAt = at,
            Note = note,
        });
        registration.Status = to;
        registration.UpdatedAt = at;
    }

    private void AddFeedback(Registration registration, Session session)
    {
        // BR-31, BR-32: ~60% người có mặt đánh giá, điểm 1–5 lệch về 4
        if (_random.Next(100) >= 60)
        {
            return;
        }

        short[] ratings = [2, 3, 3, 4, 4, 4, 5, 5, 5, 1];
        registration.Feedback = new Feedback
        {
            Rating = ratings[_random.Next(ratings.Length)],
            Comment = _random.Next(2) == 0 ? Pick(Comments) : null,
            CreatedAt = session.EndAt.AddHours(_random.Next(1, 48)),
        };
    }

    private string NewCode()
    {
        // BR-26: 8 ký tự, duy nhất
        string code;
        do
        {
            code = string.Create(CodeGenerator.Length, _random, static (span, random) =>
            {
                for (var i = 0; i < span.Length; i++)
                {
                    span[i] = CodeGenerator.Alphabet[random.Next(CodeGenerator.Alphabet.Length)];
                }
            });
        }
        while (!_codes.Add(code));

        return code;
    }

    private string Pick(string[] values) => values[_random.Next(values.Length)];

    private static DateTimeOffset Min(DateTimeOffset a, DateTimeOffset b) => a < b ? a : b;

    [LoggerMessage(Level = LogLevel.Information, Message = "Seed bỏ qua: DB đã có dữ liệu.")]
    private static partial void LogSkipped(ILogger logger);

    [LoggerMessage(Level = LogLevel.Information, Message = "Seed xong: {Events} sự kiện, {Sessions} phiên, {Registrations} lượt đăng ký.")]
    private static partial void LogSeeded(ILogger logger, int events, int sessions, int registrations);

    private sealed record Accounts(User Admin, List<User> Organisers, List<User> Staff, List<User> Speakers, List<User> Participants);
}
