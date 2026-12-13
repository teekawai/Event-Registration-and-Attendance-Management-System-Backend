using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using SEvent.Common.Paging;
using SEvent.Dtos.Certificates;
using SEvent.Entities;
using SEvent.Models;

namespace SEvent.Repositories.Certificates;

public sealed class CertificateRepository(AppDbContext db) : ICertificateRepository
{
    // FR-OR-10: sắp xếp theo tên
    private static readonly Dictionary<string, Expression<Func<EligibilityItemDto, object?>>> Sorts = new()
    {
        ["fullName"] = i => i.FullName,
    };

    private static readonly Expression<Func<Certificate, CertificateRow>> ToRow = c => new CertificateRow(
        c.Id,
        c.ParticipantId,
        c.Participant.FullName,
        c.EventId,
        c.Event.Name,
        c.Event.OrganiserId,
        c.Event.Organiser.FullName,
        c.Event.Organiser.Organization,
        c.Event.StartAt,
        c.Event.EndAt,
        c.IssuedAt);

    public Task<CertificateEventInfo?> FindEventAsync(int eventId, CancellationToken ct) =>
        db.Events.AsNoTracking()
            .Where(e => e.Id == eventId)
            .Select(e => new CertificateEventInfo(e.Id, e.OrganiserId, e.Status))
            .SingleOrDefaultAsync(ct);

    public async Task<CertificateEventInfo?> LockEventAsync(int eventId, CancellationToken ct)
    {
        if (!db.Database.IsRelational())
        {
            // DB InMemory của test không có khóa hàng
            return await FindEventAsync(eventId, ct);
        }

        return await db.Events
            .FromSql($"SELECT * FROM events WITH (UPDLOCK, ROWLOCK) WHERE id = {eventId}")
            .Select(e => new CertificateEventInfo(e.Id, e.OrganiserId, e.Status))
            .SingleOrDefaultAsync(ct);
    }

    public Task<PagedResult<EligibilityItemDto>> ListEligibilityAsync(
        int eventId, bool completed, EligibilityQuery query, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(query);

        // BR-34: danh sách xét gồm người có ít nhất 1 lượt Confirmed/Attended/Absent; Waitlisted, Cancelled không tính
        var items = db.Registrations.AsNoTracking()
            .Where(r => r.Session.EventId == eventId
                && (r.Status == RegistrationStatus.Confirmed
                    || r.Status == RegistrationStatus.Attended
                    || r.Status == RegistrationStatus.Absent))
            .GroupBy(r => new { r.ParticipantId, r.Participant.FullName, r.Participant.Email })
            .Select(g => new EligibilityItemDto
            {
                ParticipantId = g.Key.ParticipantId,
                FullName = g.Key.FullName,
                Email = g.Key.Email,
                AttendedSessions = g.Count(r => r.Status == RegistrationStatus.Attended),
                // BR-34: chỉ lượt Attended tính là có mặt; Confirmed chưa chốt điểm danh không tính
                Eligible = completed && g.Count(r => r.Status == RegistrationStatus.Attended) > 0,
                CertificateId = db.Certificates
                    .Where(c => c.EventId == eventId && c.ParticipantId == g.Key.ParticipantId)
                    .Select(c => (int?)c.Id)
                    .FirstOrDefault(),
                IssuedAt = db.Certificates
                    .Where(c => c.EventId == eventId && c.ParticipantId == g.Key.ParticipantId)
                    .Select(c => (DateTimeOffset?)c.IssuedAt)
                    .FirstOrDefault(),
            });

        if (query.Keyword is { } keyword)
        {
            items = items.Where(i => i.FullName.Contains(keyword) || i.Email.Contains(keyword));
        }

        if (query.Eligible is { } eligible)
        {
            items = items.Where(i => i.Eligible == eligible);
        }

        return items
            .ApplySort(query.Sort, Sorts, "fullName")
            .ThenBy(i => i.ParticipantId)
            .ToPagedResultAsync(query, ct);
    }

    public Task<int> CountAttendeesAsync(int eventId, CancellationToken ct) =>
        AttendeeIds(eventId).CountAsync(ct);

    public Task<int> CountCertificatesAsync(int eventId, CancellationToken ct) =>
        db.Certificates.CountAsync(c => c.EventId == eventId, ct);

    public Task<List<int>> GetAttendeesWithoutCertificateAsync(int eventId, CancellationToken ct) =>
        AttendeeIds(eventId)
            .Where(id => !db.Certificates.Any(c => c.EventId == eventId && c.ParticipantId == id))
            .ToListAsync(ct);

    public async Task<IReadOnlyList<CertificateRow>> ListByParticipantAsync(int participantId, CancellationToken ct) =>
        await db.Certificates.AsNoTracking()
            .Where(c => c.ParticipantId == participantId)
            .OrderByDescending(c => c.IssuedAt)
            .ThenByDescending(c => c.Id)
            .Select(ToRow)
            .ToListAsync(ct);

    public Task<CertificateRow?> FindAsync(int id, CancellationToken ct) =>
        db.Certificates.AsNoTracking().Where(c => c.Id == id).Select(ToRow).SingleOrDefaultAsync(ct);

    public async Task AddRangeAsync(IEnumerable<Certificate> certificates, CancellationToken ct)
    {
        db.Certificates.AddRange(certificates);
        await db.SaveChangesAsync(ct);
    }

    public Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken ct) =>
        db.Database.BeginTransactionAsync(ct);

    private IQueryable<int> AttendeeIds(int eventId) =>
        db.Registrations
            .Where(r => r.Session.EventId == eventId && r.Status == RegistrationStatus.Attended)
            .Select(r => r.ParticipantId)
            .Distinct();
}
