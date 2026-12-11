using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEvent.Common.Auth;
using SEvent.Dtos.Feedbacks;
using SEvent.Services.Feedbacks;

namespace SEvent.Controllers;

/// <summary>Đánh giá: endpoint #44, #45 trong api-contract.md.</summary>
[ApiController]
[Route("api")]
[Produces("application/json")]
public sealed class FeedbacksController(IFeedbackService feedbacks) : ControllerBase
{
    /// <summary>#44 Participant gửi đánh giá cho phiên đã có mặt (FR-PA-07).</summary>
    [HttpPost("registrations/{id:int}/feedback")]
    [Authorize(Roles = AppRoles.Participant)]
    [ProducesResponseType<FeedbackDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity, "application/problem+json")]
    public async Task<ActionResult<FeedbackDto>> Create(int id, CreateFeedbackRequest request, CancellationToken ct)
    {
        var created = await feedbacks.CreateAsync(id, request, ct);
        return CreatedAtAction(nameof(ListBySession), new { sessionId = created.SessionId }, created);
    }

    /// <summary>#45 Đánh giá và điểm trung bình của phiên (FR-OR-15, FR-SP-03).</summary>
    [HttpGet("sessions/{sessionId:int}/feedbacks")]
    [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Organiser + "," + AppRoles.Speaker)]
    [ProducesResponseType<SessionFeedbacksDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public Task<SessionFeedbacksDto> ListBySession(int sessionId, [FromQuery] FeedbackQuery query, CancellationToken ct) =>
        feedbacks.ListBySessionAsync(sessionId, query, ct);
}
