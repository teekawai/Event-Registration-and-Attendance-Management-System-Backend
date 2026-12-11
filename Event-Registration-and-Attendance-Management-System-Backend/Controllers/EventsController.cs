using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEvent.Common.Auth;
using SEvent.Common.Paging;
using SEvent.Dtos.Events;
using SEvent.Services.Events;

namespace SEvent.Controllers;

/// <summary>Sự kiện: endpoint #16–#22 trong api-contract.md.</summary>
[ApiController]
[Route("api/events")]
[Produces("application/json")]
public sealed class EventsController(IEventService events) : ControllerBase
{
    /// <summary>#16 Danh sách sự kiện, phạm vi theo role người gọi (BR-15).</summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType<PagedResult<EventListItemDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    public Task<PagedResult<EventListItemDto>> List([FromQuery] EventQuery query, CancellationToken ct) =>
        events.ListAsync(query, ct);

    /// <summary>#17 Chi tiết sự kiện kèm các phiên.</summary>
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType<EventDetailDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public Task<EventDetailDto> Get(int id, CancellationToken ct) => events.GetAsync(id, ct);

    /// <summary>#18 Admin tạo sự kiện Draft và gán Organiser (FR-AD-06).</summary>
    [HttpPost]
    [Authorize(Roles = AppRoles.Admin)]
    [ProducesResponseType<EventDetailDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<EventDetailDto>> Create(CreateEventRequest request, CancellationToken ct)
    {
        var created = await events.CreateAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    /// <summary>#19 Sửa thông tin sự kiện (FR-OR-01, FR-AD-07).</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = AppRoles.AdminOrOrganiser)]
    [ProducesResponseType<EventDetailDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity, "application/problem+json")]
    public Task<EventDetailDto> Update(int id, UpdateEventRequest request, CancellationToken ct) =>
        events.UpdateAsync(id, request, ct);

    /// <summary>#20 Xóa sự kiện Draft (BR-13).</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = AppRoles.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity, "application/problem+json")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await events.DeleteAsync(id, ct);
        return NoContent();
    }

    /// <summary>#21 Chuyển trạng thái sự kiện (FR-OR-02).</summary>
    [HttpPost("{id:int}/status")]
    [Authorize(Roles = AppRoles.AdminOrOrganiser)]
    [ProducesResponseType<EventDetailDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity, "application/problem+json")]
    public Task<EventDetailDto> ChangeStatus(int id, ChangeEventStatusRequest request, CancellationToken ct) =>
        events.ChangeStatusAsync(id, request, ct);

    /// <summary>#22 Lịch sử đổi trạng thái, mới nhất trước.</summary>
    [HttpGet("{id:int}/status-history")]
    [Authorize(Roles = AppRoles.AdminOrOrganiser)]
    [ProducesResponseType<IReadOnlyList<EventStatusHistoryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public Task<IReadOnlyList<EventStatusHistoryDto>> GetStatusHistory(int id, CancellationToken ct) =>
        events.GetStatusHistoryAsync(id, ct);
}
