using Microsoft.EntityFrameworkCore;
using SEvent.Dtos.Xml;
using SEvent.Entities;
using SEvent.Models;

namespace SEvent.Repositories.Xml;

public sealed class XmlRepository(AppDbContext db) : IXmlRepository
{
    public Task<XmlEventInfo?> FindEventAsync(int eventId, CancellationToken ct) =>
        db.Events.AsNoTracking()
            .Where(e => e.Id == eventId)
            .Select(e => new XmlEventInfo(e.Id, e.OrganiserId, e.Status, e.Category.Name))
            .SingleOrDefaultAsync(ct);

    public Task<List<XmlExportRow>> ListExportRowsAsync(int eventId, CancellationToken ct) =>
        db.Registrations.AsNoTracking()
            .Where(r => r.Session.EventId == eventId)
            .OrderBy(r => r.Session.StartAt).ThenBy(r => r.SessionId).ThenBy(r => r.RegisteredAt).ThenBy(r => r.Id)
            .Select(r => new XmlExportRow(
                r.Participant.Email, r.Participant.FullName, r.Participant.Phone, r.SessionId, r.Session.StartAt, r.Status))
            .ToListAsync(ct);

    public Task<List<XmlSessionInfo>> ListSessionsAsync(int eventId, CancellationToken ct) =>
        ToSessionInfo(db.Sessions.Where(s => s.EventId == eventId), ct);

    public Task<List<XmlSessionInfo>> LockSessionsAsync(int eventId, CancellationToken ct) =>
        ToSessionInfo(
            db.Database.IsRelational()
                // BR-22: SQL Server dùng UPDLOCK thay cho SELECT … FOR UPDATE
                ? db.Sessions.FromSql($"SELECT * FROM sessions WITH (UPDLOCK, ROWLOCK) WHERE event_id = {eventId}")
                : db.Sessions.Where(s => s.EventId == eventId),
            ct);

    public Task<List<XmlUserInfo>> FindUsersAsync(IReadOnlyCollection<string> emails, CancellationToken ct) =>
        db.Users.AsNoTracking()
            .Where(u => emails.Contains(u.Email))
            .Select(u => new XmlUserInfo(u.Id, u.Email, u.Roles.Select(r => r.Role).ToList()))
            .ToListAsync(ct);

    public Task<List<XmlActiveRegistration>> ListActiveRegistrationsAsync(
        IReadOnlyCollection<int> participantIds, CancellationToken ct) =>
        db.Registrations.AsNoTracking()
            .Where(r => participantIds.Contains(r.ParticipantId) && r.Status != RegistrationStatus.Cancelled)
            .Select(r => new XmlActiveRegistration(r.ParticipantId, r.SessionId, r.Status, r.Session.StartAt, r.Session.EndAt))
            .ToListAsync(ct);

    public Task<List<string>> FindExistingCodesAsync(IReadOnlyCollection<string> codes, CancellationToken ct) =>
        db.Registrations.Where(r => codes.Contains(r.Code)).Select(r => r.Code).ToListAsync(ct);

    public void AddUser(User user) => db.Users.Add(user);

    public void AddRegistration(Registration registration) => db.Registrations.Add(registration);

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

    private static Task<List<XmlSessionInfo>> ToSessionInfo(IQueryable<Session> sessions, CancellationToken ct) =>
        sessions.AsNoTracking()
            .Select(s => new XmlSessionInfo(
                s.Id,
                s.StartAt,
                s.EndAt,
                s.Capacity,
                s.Registrations.Count(r => r.Status == RegistrationStatus.Confirmed || r.Status == RegistrationStatus.Attended)))
            .ToListAsync(ct);
}
