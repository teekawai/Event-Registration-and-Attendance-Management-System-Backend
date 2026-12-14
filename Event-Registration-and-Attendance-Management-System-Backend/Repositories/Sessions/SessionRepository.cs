using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using SEvent.Entities;
using SEvent.Models;
using SEvent.Repositories.Registrations;

namespace SEvent.Repositories.Sessions;

public sealed class SessionRepository(AppDbContext db) : ISessionRepository
{
    public Task<Session?> FindAsync(int id, CancellationToken ct) =>
        db.Sessions.Include(s => s.Event).SingleOrDefaultAsync(s => s.Id == id, ct);

    public Task<Session?> LockAsync(int id, CancellationToken ct)
    {
        if (!db.Database.IsRelational())
        {
            return FindAsync(id, ct);
        }

        // BR-22: khóa cùng hàng với RegistrationRepository.LockSessionAsync, nên đổi sức chứa và đăng ký chạy lần lượt
        return db.Sessions
            .FromSql($"SELECT * FROM sessions WITH (UPDLOCK, ROWLOCK) WHERE id = {id}")
            .Include(s => s.Event)
            .SingleOrDefaultAsync(ct);
    }

    public Task<int?> LockVenueCapacityAsync(int venueId, CancellationToken ct)
    {
        var venues = db.Database.IsRelational()
            ? db.Venues.FromSql($"SELECT * FROM venues WITH (UPDLOCK, ROWLOCK) WHERE id = {venueId}")
            : db.Venues;
        return venues.Where(v => v.Id == venueId && !v.IsDeleted).Select(v => (int?)v.Capacity).SingleOrDefaultAsync(ct);
    }

    public Task<bool> HasVenueConflictAsync(
        int venueId, DateTimeOffset startAt, DateTimeOffset endAt, int? exceptSessionId, CancellationToken ct) =>
        db.Sessions.AnyAsync(
            s => s.VenueId == venueId
                && s.Id != exceptSessionId
                && s.Event.Status != EventStatus.Cancelled
                && s.StartAt < endAt && startAt < s.EndAt,
            ct);

    public Task<int> CountOccupiedAsync(int sessionId, CancellationToken ct) =>
        db.Registrations.CountAsync(
            r => r.SessionId == sessionId
                && (r.Status == RegistrationStatus.Confirmed || r.Status == RegistrationStatus.Attended),
            ct);

    public Task<bool> HasRegistrationsAsync(int sessionId, CancellationToken ct) =>
        db.Registrations.AnyAsync(r => r.SessionId == sessionId, ct);

    public void Add(Session session) => db.Sessions.Add(session);

    public void Remove(Session session) => db.Sessions.Remove(session);

    public Task SaveChangesAsync(CancellationToken ct) => db.SaveChangesAsync(ct);

    public Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken ct) =>
        db.Database.BeginTransactionAsync(ct);
}
