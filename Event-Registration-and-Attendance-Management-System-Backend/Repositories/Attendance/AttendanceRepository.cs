using Microsoft.EntityFrameworkCore;
using SEvent.Dtos.Attendance;
using SEvent.Entities;
using SEvent.Models;

namespace SEvent.Repositories.Attendance;

public sealed class AttendanceRepository(AppDbContext db) : IAttendanceRepository
{
    public Task<AttendanceSessionInfo?> FindSessionAsync(int sessionId, CancellationToken ct) =>
        db.Sessions.AsNoTracking()
            .Where(s => s.Id == sessionId)
            .Select(s => new AttendanceSessionInfo(s.Id, s.EventId, s.Event.OrganiserId, s.Event.Status, s.StartAt, s.EndAt))
            .SingleOrDefaultAsync(ct);

    public Task<bool> IsStaffOfEventAsync(int eventId, int userId, CancellationToken ct) =>
        db.EventStaff.AnyAsync(s => s.EventId == eventId && s.UserId == userId, ct);

    public Task<bool> IsSpeakerOfSessionAsync(int sessionId, int userId, CancellationToken ct) =>
        db.SessionSpeakers.AnyAsync(s => s.SessionId == sessionId && s.UserId == userId, ct);

    public Task<int?> FindForCheckInAsync(int sessionId, string code, string email, CancellationToken ct) =>
        db.Registrations.AsNoTracking()
            .Where(r => r.SessionId == sessionId && (r.Code == code || r.Participant.Email == email))
            .OrderBy(r => r.Status == RegistrationStatus.Cancelled)
            .ThenByDescending(r => r.RegisteredAt)
            .Select(r => (int?)r.Id)
            .FirstOrDefaultAsync(ct);

    public Task<Registration> LockRegistrationAsync(int registrationId, CancellationToken ct)
    {
        var registrations = db.Database.IsRelational()
            // BR-28: SQL Server dùng UPDLOCK thay cho SELECT … FOR UPDATE
            ? db.Registrations.FromSql($"SELECT * FROM registrations WITH (UPDLOCK, ROWLOCK) WHERE id = {registrationId}")
            : db.Registrations.Where(r => r.Id == registrationId);
        return registrations.Include(r => r.Participant).SingleAsync(ct);
    }

    public Task<List<Registration>> LockConfirmedAsync(int sessionId, CancellationToken ct)
    {
        var registrations = db.Database.IsRelational()
            // BR-29: khóa các lượt Confirmed của phiên để 2 lần chốt cùng lúc không ghi lịch sử 2 lần
            ? db.Registrations.FromSql(
                $"SELECT * FROM registrations WITH (UPDLOCK, ROWLOCK) WHERE session_id = {sessionId} AND status = 'Confirmed'")
            : db.Registrations.Where(r => r.SessionId == sessionId && r.Status == RegistrationStatus.Confirmed);
        return registrations.ToListAsync(ct);
    }

    public async Task<SessionCounts> CountAsync(int sessionId, CancellationToken ct) =>
        await db.Sessions.AsNoTracking()
            .Where(s => s.Id == sessionId)
            .Select(s => new SessionCounts(
                s.Capacity,
                s.Registrations.Count(r => r.Status == RegistrationStatus.Confirmed),
                s.Registrations.Count(r => r.Status == RegistrationStatus.Attended),
                s.Registrations.Count(r => r.Status == RegistrationStatus.Absent),
                s.Registrations.Count(r => r.Status == RegistrationStatus.Waitlisted),
                s.Registrations.Count(r => r.Status == RegistrationStatus.Cancelled)))
            .SingleAsync(ct);

    public Task<List<StaffSessionDto>> ListStaffSessionsAsync(int userId, CancellationToken ct) =>
        db.Sessions.AsNoTracking()
            .Where(s => s.Event.Staff.Any(st => st.UserId == userId))
            .Select(s => new StaffSessionDto(
                s.Id,
                s.Title,
                s.StartAt,
                s.EndAt,
                s.EventId,
                s.Event.Name,
                s.Event.Status,
                s.VenueId,
                s.Venue.Name,
                s.Capacity,
                s.Registrations.Count(r => r.Status == RegistrationStatus.Confirmed),
                s.Registrations.Count(r => r.Status == RegistrationStatus.Attended),
                s.Registrations.Count(r => r.Status == RegistrationStatus.Absent)))
            .ToListAsync(ct);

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
