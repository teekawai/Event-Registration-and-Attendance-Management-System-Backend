using SEvent.Dtos.Auth;

namespace SEvent.Services.Auth;

public interface IAuthService
{
    /// <summary>FR-PA-01: tạo Participant rồi đăng nhập luôn.</summary>
    Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct);

    /// <summary>FR-CM-01.</summary>
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct);

    /// <summary>#3a: đổi refresh token lấy access token mới.</summary>
    Task<AccessTokenResponse> RefreshAsync(RefreshRequest request, CancellationToken ct);

    /// <summary>FR-CM-05: thông tin người đang đăng nhập.</summary>
    Task<MeResponse> GetMeAsync(CancellationToken ct);
}
