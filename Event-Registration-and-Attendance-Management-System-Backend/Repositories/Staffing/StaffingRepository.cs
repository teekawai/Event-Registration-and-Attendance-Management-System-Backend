using Microsoft.EntityFrameworkCore;
using SEvent.Dtos.Staffing;
using SEvent.Entities;
using SEvent.Models;

namespace SEvent.Repositories.Staffing;

public sealed class StaffingRepository(AppDbContext db) : IStaffingRepository
{
    public Task<int?> FindEventOrganiserIdAsync(int eventId, CancellationToken ct) =>
        db.Events.Where(e => e.Id == eventId).Select(e => (int?)e.OrganiserId).SingleOrDefaultAsync(ct);

    public Task<int?> FindSessionOrganiserIdAsync(int sessionId, CancellationToken ct) =>
        db.Sessions.Where(s => s.Id == sessionId).Select(s => (int?)s.Event.OrganiserId).SingleOrDefaultAsync(ct);

    public Task<User?> FindUserForUpdateAsync(string normalizedEmail, CancellationToken ct) =>
        db.Users.Include(u => u.Roles).FirstOrDefaultAsync(u => u.Email == normalizedEmail, ct);

    public async Task<bool> HasLinksOutsideOrganiserAsync(int userId, int organiserId, CancellationToken ct) =>
        await db.Registrations.AnyAsync(r => r.ParticipantId == userId && r.Session.Event.OrganiserId != organiserId, ct)
        || await db.EventStaff.AnyAsync(s => s.UserId == userId && s.Event.OrganiserId != organiserId, ct)
        || await db.SessionSpeakers.AnyAsync(s => s.UserId == userId && s.Session.Event.OrganiserId != organiserId, ct);

    public async Task<bool> HasAnyLinkAsync(int userId, CancellationToken ct) =>
        await db.Registrations.AnyAsync(r => r.ParticipantId == userId, ct)
        || await db.EventStaff.AnyAsync(s => s.UserId == userId, ct)
        || await db.SessionSpeakers.AnyAsync(s => s.UserId == userId, ct);

    public Task<bool> IsStaffAsync(int eventId, int userId, CancellationToken ct) =>
        db.EventStaff.AnyAsync(s => s.EventId == eventId && s.UserId == userId, ct);

    public Task<bool> IsSpeakerAsync(int sessionId, int userId, CancellationToken ct) =>
        db.SessionSpeakers.AnyAsync(s => s.SessionId == sessionId && s.UserId == userId, ct);

    public Task<List<AssignedPersonDto>> ListStaffAsync(int eventId, CancellationToken ct) =>
        db.EventStaff.AsNoTracking()
            .Where(s => s.EventId == eventId)
            .Select(s => s.User)
            .OrderBy(u => u.FullName).ThenBy(u => u.Id)
            .Select(u => new AssignedPersonDto(u.Id, u.Email, u.FullName, u.Phone, u.Organization, u.PasswordHash != null))
            .ToListAsync(ct);

    public Task<List<AssignedPersonDto>> ListSpeakersAsync(int sessionId, CancellationToken ct) =>
        db.SessionSpeakers.AsNoTracking()
            .Where(s => s.SessionId == sessionId)
            .Select(s => s.User)
            .OrderBy(u => u.FullName).ThenBy(u => u.Id)
            .Select(u => new AssignedPersonDto(u.Id, u.Email, u.FullName, u.Phone, u.Organization, u.PasswordHash != null))
            .ToListAsync(ct);

    public Task<List<SpeakerSessionDto>> ListSpeakerSessionsAsync(int userId, CancellationToken ct) =>
        db.SessionSpeakers.AsNoTracking()
            .Where(s => s.UserId == userId)
            .Select(s => s.Session)
            .OrderBy(s => s.StartAt).ThenBy(s => s.Id)
            .Select(s => new SpeakerSessionDto(
                s.Id,
                s.Title,
                s.StartAt,
                s.EndAt,
                s.EventId,
                s.Event.Name,
                s.Event.Status,
                s.VenueId,
                s.Venue.Name,
                // FR-SP-01: số đăng ký = lượt có chỗ (Confirmed, Attended, Absent), không tính chờ và đã hủy (chốt 10/12)
                s.Registrations.Count(r => r.Status == RegistrationStatus.Confirmed
                    || r.Status == RegistrationStatus.Attended
                    || r.Status == RegistrationStatus.Absent)))
            .ToListAsync(ct);

    public void AddUser(User user) => db.Users.Add(user);

    public void AddStaff(EventStaff staff) => db.EventStaff.Add(staff);

    public void AddSpeaker(SessionSpeaker speaker) => db.SessionSpeakers.Add(speaker);

    public async Task<bool> RemoveStaffAsync(int eventId, int userId, CancellationToken ct)
    {
        var staff = await db.EventStaff.FirstOrDefaultAsync(s => s.EventId == eventId && s.UserId == userId, ct);
        if (staff is null)
        {
            return false;
        }

        db.EventStaff.Remove(staff);
        await db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> RemoveSpeakerAsync(int sessionId, int userId, CancellationToken ct)
    {
        var speaker = await db.SessionSpeakers.FirstOrDefaultAsync(s => s.SessionId == sessionId && s.UserId == userId, ct);
        if (speaker is null)
        {
            return false;
        }

        db.SessionSpeakers.Remove(speaker);
        await db.SaveChangesAsync(ct);
        return true;
    }

    public Task SaveChangesAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
}
