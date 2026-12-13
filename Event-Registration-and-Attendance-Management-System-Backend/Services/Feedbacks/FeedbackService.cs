using SEvent.Common.Auth;
using SEvent.Common.Errors;
using SEvent.Dtos.Feedbacks;
using SEvent.Entities;
using SEvent.Repositories.Feedbacks;

namespace SEvent.Services.Feedbacks;

public sealed class FeedbackService(IFeedbackRepository feedbacks, ICurrentUser currentUser, TimeProvider time) : IFeedbackService
{
    public async Task<FeedbackDto> CreateAsync(int registrationId, CreateFeedbackRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);

        var target = await feedbacks.FindTargetAsync(registrationId, ct)
            ?? throw AppException.NotFound("Không tìm thấy lượt đăng ký.");

        // BR-04: Participant chỉ đánh giá lượt đăng ký của mình
        if (target.ParticipantId != currentUser.Id)
        {
            throw AppException.Forbidden();
        }

        // BR-31: chỉ lượt Attended, trước khi sự kiện bị hủy
        if (target.Status != RegistrationStatus.Attended)
        {
            throw new AppException(ErrorCodes.InvalidState, "Chỉ đánh giá được phiên bạn đã có mặt.");
        }

        if (target.EventStatus == EventStatus.Cancelled)
        {
            throw new AppException(ErrorCodes.InvalidState, "Sự kiện đã bị hủy, không gửi được đánh giá.");
        }

        // BR-31: mỗi lượt tối đa 1 đánh giá, không sửa; unique index registration_id chặn khi 2 request cùng lúc
        if (target.HasFeedback)
        {
            throw AppException.Conflict("Bạn đã đánh giá phiên này.");
        }

        var feedback = new Feedback
        {
            RegistrationId = target.RegistrationId,
            Rating = (short)request.Rating.GetValueOrDefault(),
            Comment = string.IsNullOrWhiteSpace(request.Comment) ? null : request.Comment.Trim(),
            CreatedAt = time.GetUtcNow(),
        };
        await feedbacks.AddAsync(feedback, ct);

        return new FeedbackDto(feedback.Id, target.RegistrationId, target.SessionId, feedback.Rating, feedback.Comment, feedback.CreatedAt);
    }

    public async Task<SessionFeedbacksDto> ListBySessionAsync(int sessionId, FeedbackQuery query, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(query);

        var session = await feedbacks.FindSessionAsync(sessionId, ct)
            ?? throw AppException.NotFound("Không tìm thấy phiên.");

        // BR-04: Admin; Organiser chủ sự kiện; Speaker được gán vào phiên (xem ẩn danh, FR-SP-03)
        var canSeeNames = currentUser.IsAdmin
            || (currentUser.IsInRole(Role.Organiser) && session.OrganiserId == currentUser.Id);
        if (!canSeeNames
            && !(currentUser.IsInRole(Role.Speaker) && await feedbacks.IsSpeakerOfSessionAsync(sessionId, currentUser.Id, ct)))
        {
            throw AppException.Forbidden();
        }

        var (average, count) = await feedbacks.GetStatsAsync(sessionId, ct);
        var page = await feedbacks.ListAsync(sessionId, query, canSeeNames, ct);

        // BR-32: trung bình làm tròn 2 chữ số; chưa có đánh giá thì null (FE hiện "Chưa có đánh giá")
        var rounded = average is { } avg ? Math.Round((decimal)avg, 2, MidpointRounding.AwayFromZero) : (decimal?)null;

        return new SessionFeedbacksDto(
            sessionId, rounded, count, page.Items, page.Page, page.PageSize, page.TotalCount, page.TotalPages);
    }
}
