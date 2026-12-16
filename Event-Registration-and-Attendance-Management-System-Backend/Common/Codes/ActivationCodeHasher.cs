namespace SEvent.Common.Codes;

/// <summary>
/// BR-08: hash BCrypt của mã kích hoạt. Mã là chuỗi ngẫu nhiên dùng 1 lần do server sinh, không phải mật khẩu người dùng
/// tự chọn, nên dùng work factor thấp: nhập XML 2000 email mới không làm đầy CPU của VPS (#181).
/// <c>BCrypt.Verify</c> đọc work factor từ hash, mã đã cấp với work factor cũ vẫn kích hoạt được.
/// Mã 8 ký tự từ bảng 32 ký tự chỉ khoảng 40 bit: work factor thấp chấp nhận được vì mã dùng 1 lần và việc dò mã
/// online qua <c>/auth/register</c> bị chặn bởi rate limit theo IP (#182). Không hạ thêm work factor và không bỏ
/// rate limit đó khi chưa xem lại độ an toàn của mã.
/// </summary>
public static class ActivationCodeHasher
{
    public const int WorkFactor = 4;

    public static string Hash(string code) => BCrypt.Net.BCrypt.HashPassword(code, WorkFactor);
}
