using SEvent.Common.Auth;
using SEvent.Common.Errors;
using SEvent.Dtos.Auth;
using SEvent.Entities;
using SEvent.Repositories.Users;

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
        var phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim();

        var existing = await users.FindForUpdateAsync(email, ct);
        if (existing is not null)
        {
            // BR-01, FR-PA-01 3a: email duy nhất toàn hệ thống, đã là tài khoản đã kích hoạt thì 409
            if (existing.IsActivated)
            {
                throw AppException.Conflict(AuthMessages.EmailTaken, "email");
            }

            return await ActivateAsync(existing, request, fullName, phone, ct);
        }

        // BR-01: unique index trong DB là lưới an toàn khi 2 request tạo mới cùng email cùng lúc
        var user = new User
        {
            Email = email,
            // BR-05: lưu bằng BCrypt
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            FullName = fullName,
            Phone = phone,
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

    /// <summary>
    /// A4, BR-08, FR-PA-01 bước 3: kích hoạt tài khoản do Organiser/nhập XML tạo sẵn bằng đúng mã; đặt mật khẩu, xóa mã
    /// (dùng 1 lần), cập nhật họ tên/SĐT theo form, giữ nguyên role, lượt đăng ký và phân công.
    /// </summary>
    private async Task<AuthResponse> ActivateAsync(User user, RegisterRequest request, string fullName, string? phone, CancellationToken ct)
    {
        // FR-PA-01 3b: thiếu hoặc sai mã → 400 ở activationCode, tài khoản giữ nguyên chưa kích hoạt
        var code = request.ActivationCode?.Trim().ToUpperInvariant();
        if (string.IsNullOrEmpty(code) || user.ActivationCodeHash is null || !BCrypt.Net.BCrypt.Verify(code, user.ActivationCodeHash))
        {
            throw new AppException(ErrorCodes.ValidationFailed, AuthMessages.ActivationCodeInvalid,
                new Dictionary<string, string[]> { ["activationCode"] = [AuthMessages.ActivationCodeInvalid] });
        }

        // BR-05: lưu bằng BCrypt
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
        user.ActivationCodeHash = null;
        user.FullName = fullName;
        user.Phone = phone;
        await users.SaveChangesAsync(ct);

        return Issue(user);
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
