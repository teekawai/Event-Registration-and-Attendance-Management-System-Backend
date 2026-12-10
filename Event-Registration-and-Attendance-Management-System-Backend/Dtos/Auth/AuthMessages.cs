namespace SEvent.Dtos.Auth;

/// <summary>Thông báo dùng chung của nhóm Auth.</summary>
public static class AuthMessages
{
    public const string PasswordRule = "Mật khẩu 8–64 ký tự, có ít nhất 1 chữ cái và 1 chữ số.";

    /// <summary>BR-02: cùng một thông báo cho sai email và sai mật khẩu.</summary>
    public const string InvalidCredentials = "Email hoặc mật khẩu không đúng.";

    public const string SessionExpired = "Phiên đăng nhập đã hết hạn, vui lòng đăng nhập lại.";

    public const string EmailTaken = "Email đã được sử dụng.";

    /// <summary>BR-08, FR-PA-01 3b.</summary>
    public const string ActivationCodeInvalid = "Email này đã được nhà tổ chức tạo sẵn tài khoản: cần nhập đúng mã kích hoạt 8 ký tự.";
}
