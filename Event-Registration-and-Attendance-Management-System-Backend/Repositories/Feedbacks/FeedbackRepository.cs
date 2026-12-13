using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SEvent.Common.Paging;
using SEvent.Dtos.Feedbacks;
using SEvent.Entities;
using SEvent.Models;

namespace SEvent.Repositories.Feedbacks;

public sealed class FeedbackRepository(AppDbContext db) : IFeedbackRepository
{
    // FR-OR-15: sắp xếp theo thời gian hoặc số sao
    private static readonly Dictionary<string, Expression<Func<Feedback, object?>>> Sorts = new()
    {
        ["createdAt"] = f => f.CreatedAt,
        ["rating"] = f => f.Rating,
    };

    public Task<FeedbackTarget?> FindTargetAsync(int registrationId, CancellationToken ct) =>
        db.Registrations.AsNoTracking()
            .Where(r => r.Id == registrationId)
            .Select(r => new FeedbackTarget(
                r.Id, r.SessionId, r.ParticipantId, r.Status, r.Session.Event.Status, r.Feedback != null))
            .SingleOrDefaultAsync(ct);

    public Task<FeedbackSessionAccess?> FindSessionAsync(int sessionId, CancellationToken ct) =>
        db.Sessions.AsNoTracking()
            .Where(s => s.Id == sessionId)
            .Select(s => new FeedbackSessionAccess(s.Id, s.Event.OrganiserId))
            .SingleOrDefaultAsync(ct);

    public Task<bool> IsSpeakerOfSessionAsync(int sessionId, int userId, CancellationToken ct) =>
        db.SessionSpeakers.AnyAsync(ss => ss.SessionId == sessionId && ss.UserId == userId, ct);

    public async Task<(double? Average, int Count)> GetStatsAsync(int sessionId, CancellationToken ct)
    {
        var stats = await db.Feedbacks.AsNoTracking()
            .Where(f => f.Registration.SessionId == sessionId)
            .GroupBy(_ => 1)
            .Select(g => new { Average = g.Average(f => (double)f.Rating), Count = g.Count() })
            .SingleOrDefaultAsync(ct);
        return stats is null ? (null, 0) : (stats.Average, stats.Count);
    }

    public Task<PagedResult<FeedbackItemDto>> ListAsync(
        int sessionId, FeedbackQuery query, bool includeParticipantName, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(query);

        var feedbacks = db.Feedbacks.AsNoTracking().Where(f => f.Registration.SessionId == sessionId);
        if (query.Rating is { } rating)
        {
            feedbacks = feedbacks.Where(f => f.Rating == rating);
        }

        return feedbacks
            .ApplySort(query.Sort, Sorts, "-createdAt")
            .ThenByDescending(f => f.Id)
            .Select(f => new FeedbackItemDto(
                f.Id,
                f.Rating,
                f.Comment,
                includeParticipantName ? f.Registration.Participant.FullName : null,
                f.CreatedAt))
            .ToPagedResultAsync(query, ct);
    }

    public async Task AddAsync(Feedback feedback, CancellationToken ct)
    {
        db.Feedbacks.Add(feedback);
        await db.SaveChangesAsync(ct);
    }
}
