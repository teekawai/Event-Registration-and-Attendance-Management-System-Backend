using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SEvent.Common.Paging;
using SEvent.Dtos.Events;
using SEvent.Entities;
using SEvent.Models;

namespace SEvent.Repositories.Events;

public sealed class EventRepository(AppDbContext db) : IEventRepository
{
    // api-contract.md mục 1.3: lọc theo ngày dùng giờ Việt Nam (UTC+7, không có giờ mùa hè)
    private static readonly TimeSpan VietnamOffset = TimeSpan.FromHours(7);

    private static readonly Dictionary<string, Expression<Func<Event, object?>>> Sorts = new()
    {
        ["startAt"] = e => e.StartAt,
        ["name"] = e => e.Name,
        ["createdAt"] = e => e.CreatedAt,
    };

    public async Task<PagedResult<EventListItemDto>> ListAsync(
        EventQuery query, IReadOnlyCollection<EventStatus>? statuses, int? organiserId, int? ownerId, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(query);

        var events = db.Events.AsNoTracking();
        if (statuses is not null)
        {
            events = ownerId is null
                ? events.Where(e => statuses.Contains(e.Status))
                : events.Where(e => statuses.Contains(e.Status) || e.OrganiserId == ownerId);
        }

        if (organiserId is not null)
        {
            events = events.Where(e => e.OrganiserId == organiserId);
        }

        if (query.Keyword is { } keyword)
        {
            events = events.Where(e => e.Name.Contains(keyword));
        }

        if (query.CategoryId is not null)
        {
            events = events.Where(e => e.CategoryId == query.CategoryId);
        }

        if (query.Status is not null)
        {
            events = events.Where(e => e.Status == query.Status);
        }

        if (query.From is { } from)
        {
            var fromAt = new DateTimeOffset(from.ToDateTime(TimeOnly.MinValue), VietnamOffset);
            events = events.Where(e => e.StartAt >= fromAt);
        }

        if (query.To is { } to)
        {
            var toAt = new DateTimeOffset(to.AddDays(1).ToDateTime(TimeOnly.MinValue), VietnamOffset);
            events = events.Where(e => e.StartAt < toAt);
        }

        return await events
            .ApplySort(query.Sort, Sorts, "startAt")
            .ThenBy(e => e.Id)
            .Select(e => new EventListItemDto(
                e.Id,
                e.Name,
                e.Status,
                e.CategoryId,
                e.Category.Name,
                e.OrganiserId,
                e.Organiser.FullName,
                e.Organiser.Organization,
                e.StartAt,
                e.EndAt,
                e.RegistrationDeadline,
                e.Sessions.Count,
                // Chặn 0 từng phiên như chi tiết: phiên vượt chỗ không trừ vào chỗ trống phiên khác
                e.Sessions
                    .Select(s => s.Capacity - s.Registrations.Count(r =>
                        r.Status == RegistrationStatus.Confirmed || r.Status == RegistrationStatus.Attended))
                    .Sum(free => free > 0 ? free : 0),
                e.CreatedAt))
            .ToPagedResultAsync(query, ct);
    }

    public async Task<EventDetailDto?> GetDetailAsync(int id, CancellationToken ct)
    {
        var detail = await db.Events.AsNoTracking()
            .Where(e => e.Id == id)
            .Select(e => new EventDetailDto(
                e.Id,
                e.Name,
                e.Description,
                e.Status,
                e.CategoryId,
                e.Category.Name,
                new EventOrganiserDto(e.OrganiserId, e.Organiser.FullName, e.Organiser.Organization, e.Organiser.Email, e.Organiser.Phone),
                e.StartAt,
                e.EndAt,
                e.RegistrationDeadline,
                e.CreatedAt,
                e.UpdatedAt,
                Array.Empty<EventSessionDto>()))
            .SingleOrDefaultAsync(ct);
        if (detail is null)
        {
            return null;
        }

        var sessions = await db.Sessions.AsNoTracking()
            .Where(s => s.EventId == id)
            .OrderBy(s => s.StartAt).ThenBy(s => s.Id)
            .Select(s => new
            {
                s.Id,
                s.Title,
                s.StartAt,
                s.EndAt,
                s.VenueId,
                VenueName = s.Venue.Name,
                s.Capacity,
                Confirmed = s.Registrations.Count(r =>
                    r.Status == RegistrationStatus.Confirmed || r.Status == RegistrationStatus.Attended),
                Waitlisted = s.Registrations.Count(r => r.Status == RegistrationStatus.Waitlisted),
                Speakers = s.Speakers.Select(sp => sp.User.FullName).ToList(),
            })
            .ToListAsync(ct);

        return detail with
        {
            Sessions = sessions
                .Select(s => new EventSessionDto(
                    s.Id, s.Title, s.StartAt, s.EndAt, s.VenueId, s.VenueName, s.Capacity,
                    s.Confirmed, s.Waitlisted, Math.Max(0, s.Capacity - s.Confirmed), s.Speakers))
                .ToList(),
        };
    }

    public async Task<IReadOnlyList<EventStatusHistoryDto>> GetStatusHistoryAsync(int eventId, CancellationToken ct) =>
        await db.EventStatusHistory.AsNoTracking()
            .Where(h => h.EventId == eventId)
            .OrderByDescending(h => h.ChangedAt).ThenByDescending(h => h.Id)
            .Select(h => new EventStatusHistoryDto(
                h.Id, h.FromStatus, h.ToStatus, h.ChangedById, h.ChangedBy.FullName, h.ChangedAt, h.Note))
            .ToListAsync(ct);

    public Task<Event?> FindAsync(int id, CancellationToken ct) =>
        db.Events.SingleOrDefaultAsync(e => e.Id == id, ct);

    public Task<Event?> FindForDeleteAsync(int id, CancellationToken ct) =>
        db.Events
            .Include(e => e.Sessions).ThenInclude(s => s.Speakers)
            .Include(e => e.Staff)
            .Include(e => e.StatusHistory)
            .AsSplitQuery()
            .SingleOrDefaultAsync(e => e.Id == id, ct);

    public Task<bool> CategoryExistsAsync(int categoryId, CancellationToken ct) =>
        db.Categories.AnyAsync(c => c.Id == categoryId && !c.IsDeleted, ct);

    public Task<bool> IsOrganiserAsync(int userId, CancellationToken ct) =>
        db.Users.AnyAsync(u => u.Id == userId && u.Roles.Any(r => r.Role == Role.Organiser), ct);

    public Task<bool> HasSessionsAsync(int eventId, CancellationToken ct) =>
        db.Sessions.AnyAsync(s => s.EventId == eventId, ct);

    public Task<bool> HasSessionOutsideAsync(int eventId, DateTimeOffset startAt, DateTimeOffset endAt, CancellationToken ct) =>
        db.Sessions.AnyAsync(s => s.EventId == eventId && (s.StartAt < startAt || s.EndAt > endAt), ct);

    public Task<List<Registration>> GetRegistrationsAsync(int eventId, RegistrationStatus[] statuses, CancellationToken ct)
    {
        var registrations = db.Database.IsRelational()
            // BR-29: khóa như AttendanceRepository.LockConfirmedAsync để chốt điểm danh và hoàn tất sự kiện cùng lúc không ghi lịch sử 2 lần
            ? db.Registrations.FromSql(
                $"SELECT * FROM registrations WITH (UPDLOCK, ROWLOCK) WHERE session_id IN (SELECT id FROM sessions WHERE event_id = {eventId})")
            : db.Registrations;
        return registrations
            .Where(r => r.Session.EventId == eventId && statuses.Contains(r.Status))
            .ToListAsync(ct);
    }

    public void Add(Event entity) => db.Events.Add(entity);

    public void Remove(Event entity) => db.Events.Remove(entity);

    public void AddRegistrationHistory(RegistrationStatusHistory history) => db.RegistrationStatusHistory.Add(history);

    public Task SaveChangesAsync(CancellationToken ct) => db.SaveChangesAsync(ct);

    public async Task<T> InTransactionAsync<T>(Func<Task<T>> work, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(work);

        if (!db.Database.IsRelational())
        {
            return await work();
        }

        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        var result = await work();
        await transaction.CommitAsync(ct);
        return result;
    }
}
