using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SEvent.Common.Paging;
using SEvent.Dtos.Reports;
using SEvent.Entities;
using SEvent.Models;

namespace SEvent.Repositories.Reports;

public sealed class ReportRepository(AppDbContext db) : IReportRepository
{
    // report-spec.md mục 1: bỏ sự kiện Draft, Cancelled
    private static readonly EventStatus[] ReportedStatuses =
        [EventStatus.Published, EventStatus.RegistrationClosed, EventStatus.Completed];

    private static readonly Dictionary<string, Expression<Func<Registration, object?>>> DetailSorts = new()
    {
        ["registeredAt"] = r => r.RegisteredAt,
    };

    public Task<int?> FindEventOrganiserIdAsync(int eventId, CancellationToken ct) =>
        db.Events.Where(e => e.Id == eventId).Select(e => (int?)e.OrganiserId).SingleOrDefaultAsync(ct);

    public Task<List<ReportSessionRow>> ListSessionsAsync(ReportScope scope, CancellationToken ct) =>
        SessionsInScope(scope)
            .Select(s => new ReportSessionRow(
                s.Id,
                s.Title,
                s.StartAt,
                s.Capacity,
                s.EventId,
                s.Event.Name,
                s.Event.CategoryId,
                s.Event.Category.Name,
                s.Registrations.Count(r => r.Status == RegistrationStatus.Confirmed),
                s.Registrations.Count(r => r.Status == RegistrationStatus.Waitlisted),
                s.Registrations.Count(r => r.Status == RegistrationStatus.Cancelled),
                s.Registrations.Count(r => r.Status == RegistrationStatus.Attended),
                s.Registrations.Count(r => r.Status == RegistrationStatus.Absent),
                s.Registrations.Where(r => r.Feedback != null).Sum(r => (int)r.Feedback!.Rating),
                s.Registrations.Count(r => r.Feedback != null)))
            .ToListAsync(ct);

    public async Task<Dictionary<int, int>> CountCertificatesAsync(IReadOnlyCollection<int> eventIds, CancellationToken ct) =>
        (await db.Certificates
            .Where(c => eventIds.Contains(c.EventId))
            .GroupBy(c => c.EventId)
            .Select(g => new { EventId = g.Key, Count = g.Count() })
            .ToListAsync(ct))
        .ToDictionary(x => x.EventId, x => x.Count);

    public Task<List<DateTimeOffset>> ListRegisteredAtAsync(ReportScope scope, CancellationToken ct) =>
        SessionsInScope(scope).SelectMany(s => s.Registrations).Select(r => r.RegisteredAt).ToListAsync(ct);

    public Task<PagedResult<ReportDetailItemDto>> ListDetailsAsync(
        ReportScope scope, ReportGroupBy groupBy, int? groupId, RegistrationStatus? status, PagedRequest paging, CancellationToken ct)
    {
        var sessions = SessionsInScope(scope);
        if (groupId is { } id)
        {
            sessions = groupBy switch
            {
                ReportGroupBy.Category => sessions.Where(s => s.Event.CategoryId == id),
                ReportGroupBy.Event => sessions.Where(s => s.EventId == id),
                _ => sessions.Where(s => s.Id == id),
            };
        }

        var registrations = sessions.SelectMany(s => s.Registrations);

        // report-spec.md mục 4.3: không có status = ô "Tổng lượt đăng ký", tức mọi trạng thái trừ Cancelled
        registrations = status is { } wanted
            ? registrations.Where(r => r.Status == wanted)
            : registrations.Where(r => r.Status != RegistrationStatus.Cancelled);

        return registrations
            .ApplySort(paging.Sort, DetailSorts, "registeredAt")
            .ThenBy(r => r.Id)
            .Select(r => new ReportDetailItemDto(
                r.Id,
                r.Code,
                r.Status,
                r.RegisteredAt,
                r.SessionId,
                r.Session.Title,
                r.Session.EventId,
                r.Session.Event.Name,
                r.Participant.FullName,
                r.Participant.Email))
            .ToPagedResultAsync(paging, ct);
    }

    private IQueryable<Session> SessionsInScope(ReportScope scope)
    {
        var sessions = db.Sessions.AsNoTracking()
            .Where(s => ReportedStatuses.Contains(s.Event.Status)
                && s.StartAt >= scope.StartFrom
                && s.StartAt < scope.StartBefore);

        if (scope.CategoryId is { } categoryId)
        {
            sessions = sessions.Where(s => s.Event.CategoryId == categoryId);
        }

        if (scope.EventId is { } eventId)
        {
            sessions = sessions.Where(s => s.EventId == eventId);
        }

        if (scope.SessionId is { } sessionId)
        {
            sessions = sessions.Where(s => s.Id == sessionId);
        }

        if (scope.OrganiserId is { } organiserId)
        {
            sessions = sessions.Where(s => s.Event.OrganiserId == organiserId);
        }

        return sessions;
    }
}
