using System.Security.Cryptography;

namespace SEvent.Common.Codes;

/// <summary>
/// Mã 8 ký tự ngẫu nhiên dùng chung cho mã đăng ký (BR-26) và mã kích hoạt (BR-08).
/// Bảng chữ bỏ các ký tự dễ nhầm (0/O, 1/I).
/// </summary>
public static class CodeGenerator
{
    public const string Alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    public const int Length = 8;

    /// <summary>Sinh mã bằng <see cref="RandomNumberGenerator"/>; tính duy nhất do nơi gọi kiểm tra.</summary>
    public static string Generate() => RandomNumberGenerator.GetString(Alphabet, Length);
}
