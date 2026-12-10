using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SEvent.Common.Auth;
using SEvent.Common.Paging;
using SEvent.Dtos.Users;
using SEvent.Services.Users;

namespace SEvent.Controllers;

/// <summary>Người dùng: endpoint #4–#6 trong api-contract.md (FR-AD-01, FR-AD-02).</summary>
[ApiController]
[Route("api/users")]
[Produces("application/json")]
[Authorize(Roles = AppRoles.Admin)]
public sealed class UsersController(IUserService users) : ControllerBase
{
    /// <summary>#4 Danh sách người dùng: tìm theo họ tên/email, lọc role, sắp xếp, phân trang (FR-AD-01).</summary>
    [HttpGet]
    [ProducesResponseType<PagedResult<UserListItemDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    public Task<PagedResult<UserListItemDto>> List([FromQuery] UserQuery query, CancellationToken ct) =>
        users.ListAsync(query, ct);

    /// <summary>#5 Admin tạo tài khoản Organiser đã kích hoạt (FR-AD-02).</summary>
    [HttpPost("organisers")]
    [ProducesResponseType<UserListItemDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<ActionResult<UserListItemDto>> CreateOrganiser(CreateOrganiserRequest request, CancellationToken ct)
    {
        var created = await users.CreateOrganiserAsync(request, ct);
        // Contract không có endpoint xem 1 người dùng nên Location trỏ về danh sách
        return Created("/api/users", created);
    }

    /// <summary>#6 Organiser gọn cho dropdown gán sự kiện (FR-AD-06).</summary>
    [HttpGet("organisers/options")]
    [ProducesResponseType<IReadOnlyList<OrganiserOptionDto>>(StatusCodes.Status200OK)]
    public Task<IReadOnlyList<OrganiserOptionDto>> OrganiserOptions(CancellationToken ct) =>
        users.ListOrganiserOptionsAsync(ct);
}
