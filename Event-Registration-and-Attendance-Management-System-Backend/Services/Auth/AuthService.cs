using SEvent.Common.Auth;
using SEvent.Common.Errors;
using SEvent.Dtos.Auth;
using SEvent.Entities;
using SEvent.Repositories;

namespace SEvent.Services.Auth;

public sealed class AuthService(IUserRepository users, ITokenService tokens, ICurrentUser currentUser, TimeProvider time)
    : IAuthService
{
    // So mật khẩu với hash giả khi email không tồn tại để thời gian phản hồi như nhau (BR-02)
    private static readonly string DummyPasswordHash = BCrypt.Net.BCrypt.HashPassword("dummy-password-0");

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);

        var fullName = request.FullName!.Trim();
        if (fullName.Length < 2)
        {
            throw new AppException(ErrorCodes.ValidationFailed, "Dữ liệu không hợp lệ.",
                new Dictionary<string, string[]> { ["fullName"] = ["Họ tên từ 2 đến 100 ký tự."] });
        }

        var email = NormalizeEmail(request.Email!);

        // BR-01: email duy nhất toàn hệ thống; unique index trong DB là lưới an toàn khi 2 request cùng lúc
        if (await users.EmailExistsAsync(email, ct))
        {
            throw AppException.Conflict(AuthMessages.EmailTaken, "email");
        }

        var user = new User
        {
            Email = email,
            // BR-05: lưu bằng BCrypt
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            FullName = fullName,
            Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim(),
            CreatedAt = time.GetUtcNow(),
        };
        // FR-PA-01: tự đăng ký luôn là Participant
        user.Roles.Add(new UserRole { Role = Role.Participant });
        await users.AddAsync(user, ct);

        return Issue(user);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);

        var user = await users.FindByEmailAsync(NormalizeEmail(request.Email!), ct);
        var passwordOk = BCrypt.Net.BCrypt.Verify(request.Password, user?.PasswordHash ?? DummyPasswordHash);

        // BR-02, FR-CM-01 3a: sai email, sai mật khẩu hay tài khoản chưa kích hoạt (A4) đều cùng một lỗi
        if (user is null || !user.IsActivated || !passwordOk)
        {
            throw new AppException(ErrorCodes.InvalidCredentials, AuthMessages.InvalidCredentials);
        }

        return Issue(user);
    }

    public async Task<AccessTokenResponse> RefreshAsync(RefreshRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);

        var userId = await tokens.ValidateRefreshTokenAsync(request.RefreshToken!);
        var user = userId is null ? null : await users.FindByIdAsync(userId.Value, ct);
        if (user is null || !user.IsActivated)
        {
            throw new AppException(ErrorCodes.Unauthorized, AuthMessages.SessionExpired);
        }

        // BR-03: chỉ cấp access token mới (role đọc lại từ DB); refresh token hết hạn thì đăng nhập lại
        var access = tokens.CreateAccessToken(user);
        return new AccessTokenResponse(access.Token, access.ExpiresAt);
    }

    public async Task<MeResponse> GetMeAsync(CancellationToken ct)
    {
        var user = await users.FindByIdAsync(currentUser.Id, ct)
            ?? throw new AppException(ErrorCodes.Unauthorized, AuthMessages.SessionExpired);

        return new MeResponse(user.Id, user.Email, user.FullName, user.Phone, user.Organization, user.SortedRoles());
    }

    // BR-01: email không phân biệt hoa thường, lưu và so sánh dạng chữ thường
    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

    private AuthResponse Issue(User user)
    {
        var access = tokens.CreateAccessToken(user);
        var refresh = tokens.CreateRefreshToken(user);
        return new AuthResponse(access.Token, access.ExpiresAt, refresh.Token, refresh.ExpiresAt,
            new AuthUserDto(user.Id, user.Email, user.FullName, user.SortedRoles()));
    }
}
