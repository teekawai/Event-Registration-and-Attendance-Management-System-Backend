using SEvent.Common.Errors;
using SEvent.Common.Paging;
using SEvent.Dtos.Auth;
using SEvent.Dtos.Users;
using SEvent.Entities;
using SEvent.Repositories.Users;

namespace SEvent.Services.Users;

public sealed class UserService(IUserRepository users, TimeProvider time) : IUserService
{
    public Task<PagedResult<UserListItemDto>> ListAsync(UserQuery query, CancellationToken ct) => users.ListAsync(query, ct);

    public async Task<UserListItemDto> CreateOrganiserAsync(CreateOrganiserRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);

        var fullName = request.FullName!.Trim();
        if (fullName.Length < 2)
        {
            throw new AppException(ErrorCodes.ValidationFailed, "Dữ liệu không hợp lệ.",
                new Dictionary<string, string[]> { ["fullName"] = ["Họ tên từ 2 đến 100 ký tự."] });
        }

        var organization = request.Organization!.Trim();
        if (organization.Length == 0)
        {
            throw new AppException(ErrorCodes.ValidationFailed, "Dữ liệu không hợp lệ.",
                new Dictionary<string, string[]> { ["organization"] = ["Tên đơn vị là bắt buộc."] });
        }

        // BR-01: email duy nhất toàn hệ thống, so chữ thường; unique index trong DB là lưới an toàn khi 2 request cùng lúc
        var email = request.Email!.Trim().ToLowerInvariant();
        if (await users.EmailExistsAsync(email, ct))
        {
            throw AppException.Conflict(AuthMessages.EmailTaken, "email");
        }

        var user = new User
        {
            Email = email,
            // BR-05: lưu bằng BCrypt; có mật khẩu nên tài khoản đã kích hoạt (FR-AD-02 bước 4)
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            FullName = fullName,
            Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim(),
            Organization = organization,
            CreatedAt = time.GetUtcNow(),
        };
        // A1: Organiser chỉ có đúng role Organiser
        user.Roles.Add(new UserRole { Role = Role.Organiser });
        await users.AddAsync(user, ct);

        return new UserListItemDto(
            user.Id, user.Email, user.FullName, [Role.Organiser], user.Phone, user.Organization, true, user.CreatedAt);
    }

    public async Task<IReadOnlyList<OrganiserOptionDto>> ListOrganiserOptionsAsync(CancellationToken ct) =>
        await users.ListOrganiserOptionsAsync(ct);
}
