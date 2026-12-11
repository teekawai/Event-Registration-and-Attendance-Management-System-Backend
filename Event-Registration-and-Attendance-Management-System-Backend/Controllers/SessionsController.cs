using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEvent.Common.Auth;
using SEvent.Dtos.Events;
using SEvent.Dtos.Sessions;
using SEvent.Services.Sessions;

namespace SEvent.Controllers;

/// <summary>Phiên: endpoint #23–#26 trong api-contract.md (FR-OR-03).</summary>
[ApiController]
[Route("api")]
[Produces("application/json")]
public sealed class SessionsController(ISessionService sessions) : ControllerBase
{
    /// <summary>#23 Danh sách phiên của sự kiện, cùng phạm vi xem với #17.</summary>
    [HttpGet("events/{eventId:int}/sessions")]
    [AllowAnonymous]
    [ProducesResponseType<IReadOnlyList<EventSessionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public Task<IReadOnlyList<EventSessionDto>> List(int eventId, CancellationToken ct) => sessions.ListAsync(eventId, ct);

    /// <summary>#24 Thêm phiên.</summary>
    [HttpPost("events/{eventId:int}/sessions")]
    [Authorize(Roles = AppRoles.AdminOrOrganiser)]
    [ProducesResponseType<EventSessionDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity, "application/problem+json")]
    public async Task<ActionResult<EventSessionDto>> Create(int eventId, SessionRequest request, CancellationToken ct)
    {
        var created = await sessions.CreateAsync(eventId, request, ct);
        return CreatedAtAction(nameof(List), new { eventId }, created);
    }

    /// <summary>#25 Sửa phiên; tăng sức chứa thì tự đẩy danh sách chờ (BR-20, BR-23).</summary>
    [HttpPut("sessions/{id:int}")]
    [Authorize(Roles = AppRoles.AdminOrOrganiser)]
    [ProducesResponseType<EventSessionDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity, "application/problem+json")]
    public Task<EventSessionDto> Update(int id, SessionRequest request, CancellationToken ct) =>
        sessions.UpdateAsync(id, request, ct);

    /// <summary>#26 Xóa phiên chưa có lượt đăng ký (BR-21).</summary>
    [HttpDelete("sessions/{id:int}")]
    [Authorize(Roles = AppRoles.AdminOrOrganiser)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity, "application/problem+json")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await sessions.DeleteAsync(id, ct);
        return NoContent();
    }
}
