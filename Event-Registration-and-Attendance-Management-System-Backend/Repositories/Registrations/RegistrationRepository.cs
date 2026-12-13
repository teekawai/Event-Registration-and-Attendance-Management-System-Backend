using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using SEvent.Common.Paging;
using SEvent.Dtos.Registrations;
using SEvent.Entities;
using SEvent.Models;

namespace SEvent.Repositories.Registrations;

public sealed class RegistrationRepository(AppDbContext db) : IRegistrationRepository
{
    // FR-PA-06
    private static readonly Dictionary<string, Expression<Func<MyRegistrationItemDto, object?>>> MySorts = new()
    {
        ["registeredAt"] = i => i.RegisteredAt,
        ["sessionStartAt"] = i => i.SessionStartAt,
    };

    // FR-OR-06
    private static readonly Dictionary<string, Expression<Func<SessionRegistrationItemDto, object?>>> SessionSorts = new()
    {
        ["registeredAt"] = i => i.RegisteredAt,
        ["fullName"] = i => i.FullName,
        ["checkInAt"] = i => i.CheckInAt,
    };

    private static readonly Expression<Func<Session, RegistrationSessionInfo>> ToSessionInfo = s => new RegistrationSessionInfo(
        s.Id, s.Title, s.StartAt, s.EndAt, s.Capacity, s.EventId, s.Event.Status, s.Event.RegistrationDeadline, s.Event.OrganiserId);

    public Task<RegistrationSessionInfo?> FindSessionAsync(int sessionId, CancellationToken ct) =>
        db.Sessions.AsNoTracking().Where(s => s.Id == sessionId).Select(ToSessionInfo).SingleOrDefaultAsync(ct);

    public Task<RegistrationSessionInfo?> LockSessionAsync(int sessionId, CancellationToken ct)
    {
        if (!db.Database.IsRelational())
        {
            return FindSessionAsync(sessionId, ct);
        }

        // BR-22: SQL Server dùng UPDLOCK thay cho SELECT … FOR UPDATE
        return db.Sessions
            .FromSql($"SELECT * FROM sessions WITH (UPDLOCK, ROWLOCK) WHERE id = {sessionId}")
            .AsNoTracking()
            .Select(ToSessionInfo)
            .SingleOrDefaultAsync(ct);
    }

    public Task<int?> FindSessionIdAsync(int registrationId, CancellationToken ct) =>
        db.Registrations.Where(r => r.Id == registrationId).Select(r => (int?)r.SessionId).SingleOrDefaultAsync(ct);

    public Task<bool> HasActiveRegistrationAsync(int sessionId, int participantId, CancellationToken ct) =>
        db.Registrations.AnyAsync(
            r => r.SessionId == sessionId && r.ParticipantId == participantId && r.Status != RegistrationStatus.Cancelled, ct);

    public Task<string?> FindConflictingSessionTitleAsync(
        int participantId, int sessionId, DateTimeOffset startAt, DateTimeOffset endAt, CancellationToken ct) =>
        db.Registrations
            .Where(r => r.ParticipantId == participantId
                && r.SessionId != sessionId
                && (r.Status == RegistrationStatus.Confirmed || r.Status == RegistrationStatus.Waitlisted)
                // BR-19: [a, b) và [c, d) trùng khi a < d và c < b
                && r.Session.StartAt < endAt && startAt < r.Session.EndAt)
            .OrderBy(r => r.Session.StartAt)
            .Select(r => r.Session.Title)
            .FirstOrDefaultAsync(ct);

    public Task<int> CountOccupiedAsync(int sessionId, CancellationToken ct) =>
        db.Registrations.CountAsync(
            r => r.SessionId == sessionId && (r.Status == RegistrationStatus.Confirmed || r.Status == RegistrationStatus.Attended), ct);

    public Task<bool> CodeExistsAsync(string code, CancellationToken ct) => db.Registrations.AnyAsync(r => r.Code == code, ct);

    public async Task<int> GetWaitlistPositionAsync(int sessionId, DateTimeOffset registeredAt, int id, CancellationToken ct) =>
        await db.Registrations.CountAsync(
            w => w.SessionId == sessionId && w.Status == RegistrationStatus.Waitlisted
                && (w.RegisteredAt < registeredAt || (w.RegisteredAt == registeredAt && w.Id < id)), ct) + 1;

    public Task<Registration?> FindTrackedAsync(int id, CancellationToken ct) =>
        db.Registrations.SingleOrDefaultAsync(r => r.Id == id, ct);

    public Task<List<Registration>> GetWaitlistHeadAsync(int sessionId, int take, CancellationToken ct) =>
        db.Registrations
            .Where(r => r.SessionId == sessionId && r.Status == RegistrationStatus.Waitlisted)
            .OrderBy(r => r.RegisteredAt).ThenBy(r => r.Id)
            .Take(take)
            .ToListAsync(ct);

    public async Task AddAsync(Registration registration, CancellationToken ct)
    {
        db.Registrations.Add(registration);
        await db.SaveChangesAsync(ct);
    }

    public Task SaveChangesAsync(CancellationToken ct) => db.SaveChangesAsync(ct);

    public Task<PagedResult<MyRegistrationItemDto>> ListByParticipantAsync(
        int participantId, MyRegistrationQuery query, DateTimeOffset now, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(query);

        // BR-15: kể cả sự kiện đã Cancelled
        var registrations = db.Registrations.AsNoTracking().Where(r => r.ParticipantId == participantId);
        if (query.Status is { } status)
        {
            registrations = registrations.Where(r => r.Status == status);
        }

        if (query.EventId is { } eventId)
        {
            registrations = registrations.Where(r => r.Session.EventId == eventId);
        }

        return registrations
            .Select(r => new MyRegistrationItemDto
            {
                Id = r.Id,
                Code = r.Code,
                Status = r.Status,
                WaitlistPosition = r.Status == RegistrationStatus.Waitlisted
                    ? db.Registrations.Count(w => w.SessionId == r.SessionId && w.Status == RegistrationStatus.Waitlisted
                        && (w.RegisteredAt < r.RegisteredAt || (w.RegisteredAt == r.RegisteredAt && w.Id < r.Id))) + 1
                    : null,
                RegisteredAt = r.RegisteredAt,
                CheckInAt = r.CheckInAt,
                SessionId = r.SessionId,
                SessionTitle = r.Session.Title,
                SessionStartAt = r.Session.StartAt,
                SessionEndAt = r.Session.EndAt,
                VenueName = r.Session.Venue.Name,
                EventId = r.Session.EventId,
                EventName = r.Session.Event.Name,
                EventStatus = r.Session.Event.Status,
                // BR-25
                CanCancel = (r.Status == RegistrationStatus.Confirmed || r.Status == RegistrationStatus.Waitlisted)
                    && now < r.Session.StartAt,
                // BR-31
                CanFeedback = r.Status == RegistrationStatus.Attended
                    && r.Session.Event.Status != EventStatus.Cancelled
                    && r.Feedback == null,
            })
            .ApplySort(query.Sort, MySorts, "-registeredAt")
            .ThenBy(i => i.Id)
            .ToPagedResultAsync(query, ct);
    }

    public Task<PagedResult<SessionRegistrationItemDto>> ListBySessionAsync(
        int sessionId, SessionRegistrationQuery query, IReadOnlyCollection<RegistrationStatus>? defaultStatuses, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(query);

        var registrations = db.Registrations.AsNoTracking().Where(r => r.SessionId == sessionId);
        if (query.Status is { } status)
        {
            registrations = registrations.Where(r => r.Status == status);
        }
        else if (defaultStatuses is not null)
        {
            registrations = registrations.Where(r => defaultStatuses.Contains(r.Status));
        }

        if (query.Keyword is { } keyword)
        {
            registrations = registrations.Where(r =>
                r.Participant.FullName.Contains(keyword) || r.Participant.Email.Contains(keyword) || r.Code.Contains(keyword));
        }

        return registrations
            .Select(r => new SessionRegistrationItemDto
            {
                Id = r.Id,
                Code = r.Code,
                ParticipantId = r.ParticipantId,
                FullName = r.Participant.FullName,
                Email = r.Participant.Email,
                Status = r.Status,
                // BR-24
                WaitlistPosition = r.Status == RegistrationStatus.Waitlisted
                    ? db.Registrations.Count(w => w.SessionId == r.SessionId && w.Status == RegistrationStatus.Waitlisted
                        && (w.RegisteredAt < r.RegisteredAt || (w.RegisteredAt == r.RegisteredAt && w.Id < r.Id))) + 1
                    : null,
                Source = r.Source,
                RegisteredAt = r.RegisteredAt,
                CheckInAt = r.CheckInAt,
            })
            .ApplySort(query.Sort, SessionSorts, "registeredAt")
            .ThenBy(i => i.Id)
            .ToPagedResultAsync(query, ct);
    }

    public Task<RegistrationDetailRow?> FindDetailAsync(int id, CancellationToken ct) =>
        db.Registrations.AsNoTracking()
            .Where(r => r.Id == id)
            .Select(r => new RegistrationDetailRow(
                r.Id,
                r.Code,
                r.Status,
                r.Source,
                r.Status == RegistrationStatus.Waitlisted
                    ? db.Registrations.Count(w => w.SessionId == r.SessionId && w.Status == RegistrationStatus.Waitlisted
                        && (w.RegisteredAt < r.RegisteredAt || (w.RegisteredAt == r.RegisteredAt && w.Id < r.Id))) + 1
                    : null,
                r.RegisteredAt,
                r.CheckInAt,
                new RegistrationParticipantDto(r.ParticipantId, r.Participant.FullName, r.Participant.Email, r.Participant.Phone),
                new RegistrationSessionDto(r.SessionId, r.Session.Title, r.Session.StartAt, r.Session.EndAt, r.Session.Venue.Name),
                new RegistrationEventDto(r.Session.EventId, r.Session.Event.Name, r.Session.Event.Status),
                r.Session.Event.OrganiserId))
            .SingleOrDefaultAsync(ct);

    public async Task<IReadOnlyList<RegistrationHistoryDto>> GetHistoryAsync(int registrationId, CancellationToken ct) =>
        await db.RegistrationStatusHistory.AsNoTracking()
            .Where(h => h.RegistrationId == registrationId)
            // FR-OR-07: mới nhất trước
            .OrderByDescending(h => h.ChangedAt).ThenByDescending(h => h.Id)
            .Select(h => new RegistrationHistoryDto(
                h.FromStatus, h.ToStatus, h.ChangedAt, h.ChangedById, h.ChangedBy == null ? null : h.ChangedBy.FullName, h.Note))
            .ToListAsync(ct);

    public async Task<IReadOnlyList<WaitlistItemDto>> ListWaitlistAsync(int sessionId, CancellationToken ct)
    {
        var rows = await db.Registrations.AsNoTracking()
            .Where(r => r.SessionId == sessionId && r.Status == RegistrationStatus.Waitlisted)
            .OrderBy(r => r.RegisteredAt).ThenBy(r => r.Id)
            .Select(r => new { r.Id, r.Code, r.ParticipantId, r.Participant.FullName, r.Participant.Email, r.RegisteredAt })
            .ToListAsync(ct);

        // BR-24: số thứ tự tính khi đọc
        return rows
            .Select((r, index) => new WaitlistItemDto(index + 1, r.Id, r.Code, r.ParticipantId, r.FullName, r.Email, r.RegisteredAt))
            .ToList();
    }

    public Task<bool> IsStaffOfEventAsync(int eventId, int userId, CancellationToken ct) =>
        db.EventStaff.AnyAsync(s => s.EventId == eventId && s.UserId == userId, ct);

    public Task<bool> IsSpeakerOfSessionAsync(int sessionId, int userId, CancellationToken ct) =>
        db.SessionSpeakers.AnyAsync(s => s.SessionId == sessionId && s.UserId == userId, ct);

    public Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken ct) =>
        db.Database.BeginTransactionAsync(ct);
}
