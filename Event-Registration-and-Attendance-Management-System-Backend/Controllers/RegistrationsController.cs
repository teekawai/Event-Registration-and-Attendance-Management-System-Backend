using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEvent.Common.Auth;
using SEvent.Common.Paging;
using SEvent.Dtos.Registrations;
using SEvent.Services.Registrations;

namespace SEvent.Controllers;

/// <summary>Đăng ký và danh sách chờ: endpoint #35–#40 trong api-contract.md.</summary>
[ApiController]
[Route("api")]
[Produces("application/json")]
public sealed class RegistrationsController(IRegistrationService registrations) : ControllerBase
{
    private const string RegistrationViewers = AppRoles.Admin + "," + AppRoles.Organiser + "," + AppRoles.Staff;

    /// <summary>#35 Đăng ký phiên, kết quả <c>Confirmed</c> hoặc <c>Waitlisted</c> (FR-PA-04).</summary>
    [HttpPost("sessions/{sessionId:int}/registrations")]
    [Authorize(Roles = AppRoles.Participant)]
    [ProducesResponseType<RegistrationResultDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity, "application/problem+json")]
    public async Task<ActionResult<RegistrationResultDto>> Register(int sessionId, CancellationToken ct)
    {
        var result = await registrations.RegisterAsync(sessionId, ct);
        return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
    }

    /// <summary>#36 Các lượt đăng ký của Participant đang đăng nhập (FR-PA-06).</summary>
    [HttpGet("me/registrations")]
    [Authorize(Roles = AppRoles.Participant)]
    [ProducesResponseType<PagedResult<MyRegistrationItemDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    public Task<PagedResult<MyRegistrationItemDto>> ListMine([FromQuery] MyRegistrationQuery query, CancellationToken ct) =>
        registrations.ListMineAsync(query, ct);

    /// <summary>#37 Hủy lượt đăng ký, tự đẩy danh sách chờ (FR-PA-05).</summary>
    [HttpPost("registrations/{id:int}/cancel")]
    [Authorize(Roles = AppRoles.Participant)]
    [ProducesResponseType<RegistrationResultDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity, "application/problem+json")]
    public Task<RegistrationResultDto> Cancel(int id, CancellationToken ct) => registrations.CancelAsync(id, ct);

    /// <summary>#38 Danh sách lượt đăng ký của phiên (FR-OR-06, FR-ST-02, FR-SP-02).</summary>
    [HttpGet("sessions/{sessionId:int}/registrations")]
    [Authorize(Roles = RegistrationViewers + "," + AppRoles.Speaker)]
    [ProducesResponseType<PagedResult<SessionRegistrationItemDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public Task<PagedResult<SessionRegistrationItemDto>> ListBySession(
        int sessionId, [FromQuery] SessionRegistrationQuery query, CancellationToken ct) =>
        registrations.ListBySessionAsync(sessionId, query, ct);

    /// <summary>#39 Chi tiết lượt đăng ký kèm lịch sử trạng thái (FR-OR-07, FR-PA-06).</summary>
    [HttpGet("registrations/{id:int}")]
    [Authorize(Roles = RegistrationViewers + "," + AppRoles.Participant)]
    [ProducesResponseType<RegistrationDetailDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public Task<RegistrationDetailDto> Get(int id, CancellationToken ct) => registrations.GetAsync(id, ct);

    /// <summary>#40 Danh sách chờ của phiên theo thứ tự, không phân trang (FR-OR-08).</summary>
    [HttpGet("sessions/{sessionId:int}/waitlist")]
    [Authorize(Roles = AppRoles.AdminOrOrganiser)]
    [ProducesResponseType<IReadOnlyList<WaitlistItemDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public Task<IReadOnlyList<WaitlistItemDto>> ListWaitlist(int sessionId, CancellationToken ct) =>
        registrations.ListWaitlistAsync(sessionId, ct);
}
