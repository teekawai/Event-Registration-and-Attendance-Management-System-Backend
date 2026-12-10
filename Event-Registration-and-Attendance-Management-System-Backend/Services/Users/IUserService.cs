using SEvent.Common.Paging;
using SEvent.Dtos.Users;

namespace SEvent.Services.Users;

public interface IUserService
{
    Task<PagedResult<UserListItemDto>> ListAsync(UserQuery query, CancellationToken ct);

    Task<UserListItemDto> CreateOrganiserAsync(CreateOrganiserRequest request, CancellationToken ct);

    Task<IReadOnlyList<OrganiserOptionDto>> ListOrganiserOptionsAsync(CancellationToken ct);
}
