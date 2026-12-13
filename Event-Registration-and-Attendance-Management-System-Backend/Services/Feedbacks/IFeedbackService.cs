using SEvent.Dtos.Feedbacks;

namespace SEvent.Services.Feedbacks;

public interface IFeedbackService
{
    Task<FeedbackDto> CreateAsync(int registrationId, CreateFeedbackRequest request, CancellationToken ct);

    Task<SessionFeedbacksDto> ListBySessionAsync(int sessionId, FeedbackQuery query, CancellationToken ct);
}
