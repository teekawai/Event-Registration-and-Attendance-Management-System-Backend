using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEvent.Common.Auth;
using SEvent.Common.Paging;
using SEvent.Dtos.Venues;
using SEvent.Services.Venues;

namespace SEvent.Controllers;

/// <summary>FR-AD-05 Quản lý địa điểm. Xem: Admin, Organiser; thêm/sửa/xóa: Admin.</summary>
[ApiController]
[Route("api/venues")]
[Produces("application/json")]
[Authorize(Roles = AppRoles.AdminOrOrganiser)]
public sealed class VenuesController(IVenueService venues) : ControllerBase
{
    /// <summary>#11 Danh sách địa điểm: <c>q</c> tìm tên/địa chỉ, lọc <c>minCapacity</c>, sắp xếp <c>name</c>, <c>capacity</c>, <c>createdAt</c>.</summary>
    [HttpGet]
    [ProducesResponseType<PagedResult<VenueDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
    public Task<PagedResult<VenueDto>> List([FromQuery] VenueQuery query, CancellationToken ct) => venues.ListAsync(query, ct);

    /// <summary>#12 Chi tiết một địa điểm.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<VenueDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public Task<VenueDto> Get(int id, CancellationToken ct) => venues.GetAsync(id, ct);

    /// <summary>#13 Thêm địa điểm (Admin).</summary>
    [Authorize(Roles = AppRoles.Admin)]
    [HttpPost]
    [ProducesResponseType<VenueDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<ActionResult<VenueDto>> Create(VenueRequest request, CancellationToken ct)
    {
        var created = await venues.CreateAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    /// <summary>#14 Sửa địa điểm (Admin).</summary>
    [Authorize(Roles = AppRoles.Admin)]
    [HttpPut("{id:int}")]
    [ProducesResponseType<VenueDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
    public Task<VenueDto> Update(int id, VenueRequest request, CancellationToken ct) => venues.UpdateAsync(id, request, ct);

    /// <summary>#15 Xóa mềm địa điểm (Admin).</summary>
    [Authorize(Roles = AppRoles.Admin)]
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await venues.DeleteAsync(id, ct);
        return NoContent();
    }
}
