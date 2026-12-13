using SEvent.Common.Paging;
using SEvent.Dtos.Feedbacks;
using SEvent.Entities;

namespace SEvent.Repositories.Feedbacks;

/// <summary>Lượt đăng ký kèm thông tin cần để xét gửi đánh giá (BR-31).</summary>
public sealed record FeedbackTarget(int RegistrationId, int SessionId, int ParticipantId, RegistrationStatus Status, EventStatus EventStatus, bool HasFeedback);

/// <summary>Phiên kèm chủ sự kiện, để kiểm tra quyền xem đánh giá (BR-04).</summary>
public sealed record FeedbackSessionAccess(int SessionId, int OrganiserId);

public interface IFeedbackRepository
{
    Task<FeedbackTarget?> FindTargetAsync(int registrationId, CancellationToken ct);

    Task<FeedbackSessionAccess?> FindSessionAsync(int sessionId, CancellationToken ct);

    Task<bool> IsSpeakerOfSessionAsync(int sessionId, int userId, CancellationToken ct);

    /// <summary>Điểm trung bình (chưa làm tròn) và số đánh giá của cả phiên.</summary>
    Task<(double? Average, int Count)> GetStatsAsync(int sessionId, CancellationToken ct);

    Task<PagedResult<FeedbackItemDto>> ListAsync(int sessionId, FeedbackQuery query, bool includeParticipantName, CancellationToken ct);

    Task AddAsync(Feedback feedback, CancellationToken ct);
}
