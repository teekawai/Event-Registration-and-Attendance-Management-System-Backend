using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEvent.Common.Auth;
using SEvent.Dtos.Staffing;
using SEvent.Services.Staffing;

namespace SEvent.Controllers;

/// <summary>Staff và Speaker: endpoint #27–#32, #34 trong api-contract.md (FR-OR-04, FR-OR-05, FR-SP-01).</summary>
[ApiController]
[Route("api")]
[Produces("application/json")]
public sealed class StaffingController(IStaffingService staffing) : ControllerBase
{
    /// <summary>#27 Danh sách Staff của sự kiện (FR-OR-04).</summary>
    [HttpGet("events/{eventId:int}/staff")]
    [Authorize(Roles = AppRoles.AdminOrOrganiser)]
    [ProducesResponseType<IReadOnlyList<AssignedPersonDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public Task<IReadOnlyList<AssignedPersonDto>> ListStaff(int eventId, CancellationToken ct) =>
        staffing.ListStaffAsync(eventId, ct);

    /// <summary>#28 Gán Staff vào sự kiện theo email; tạo tài khoản chưa kích hoạt nếu chưa có (BR-07, BR-08).</summary>
    [HttpPost("events/{eventId:int}/staff")]
    [Authorize(Roles = AppRoles.AdminOrOrganiser)]
    [ProducesResponseType<AssignResultDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<ActionResult<AssignResultDto>> AssignStaff(int eventId, AssignPersonRequest request, CancellationToken ct)
    {
        var result = await staffing.AssignStaffAsync(eventId, request, ct);
        return CreatedAtAction(nameof(ListStaff), new { eventId }, result);
    }

    /// <summary>#29 Gỡ Staff khỏi sự kiện, không xóa tài khoản (BR-07).</summary>
    [HttpDelete("events/{eventId:int}/staff/{userId:int}")]
    [Authorize(Roles = AppRoles.AdminOrOrganiser)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<IActionResult> RemoveStaff(int eventId, int userId, CancellationToken ct)
    {
        await staffing.RemoveStaffAsync(eventId, userId, ct);
        return NoContent();
    }

    /// <summary>#30 Danh sách Speaker của phiên (FR-OR-05).</summary>
    [HttpGet("sessions/{sessionId:int}/speakers")]
    [Authorize(Roles = AppRoles.AdminOrOrganiser)]
    [ProducesResponseType<IReadOnlyList<AssignedPersonDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public Task<IReadOnlyList<AssignedPersonDto>> ListSpeakers(int sessionId, CancellationToken ct) =>
        staffing.ListSpeakersAsync(sessionId, ct);

    /// <summary>#31 Gán Speaker vào phiên theo email; tạo tài khoản chưa kích hoạt nếu chưa có (BR-07, BR-08).</summary>
    [HttpPost("sessions/{sessionId:int}/speakers")]
    [Authorize(Roles = AppRoles.AdminOrOrganiser)]
    [ProducesResponseType<AssignResultDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<ActionResult<AssignResultDto>> AssignSpeaker(int sessionId, AssignPersonRequest request, CancellationToken ct)
    {
        var result = await staffing.AssignSpeakerAsync(sessionId, request, ct);
        return CreatedAtAction(nameof(ListSpeakers), new { sessionId }, result);
    }

    /// <summary>#32 Gỡ Speaker khỏi phiên, không xóa tài khoản (BR-07).</summary>
    [HttpDelete("sessions/{sessionId:int}/speakers/{userId:int}")]
    [Authorize(Roles = AppRoles.AdminOrOrganiser)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<IActionResult> RemoveSpeaker(int sessionId, int userId, CancellationToken ct)
    {
        await staffing.RemoveSpeakerAsync(sessionId, userId, ct);
        return NoContent();
    }

    /// <summary>#34 Các phiên Speaker đang đăng nhập được gán (FR-SP-01).</summary>
    [HttpGet("me/speaker-sessions")]
    [Authorize(Roles = AppRoles.Speaker)]
    [ProducesResponseType<IReadOnlyList<SpeakerSessionDto>>(StatusCodes.Status200OK)]
    public Task<IReadOnlyList<SpeakerSessionDto>> MySpeakerSessions(CancellationToken ct) =>
        staffing.ListMySpeakerSessionsAsync(ct);
}
