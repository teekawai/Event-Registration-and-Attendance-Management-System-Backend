namespace SEvent.Common.Auth;

/// <summary>Tên claim trong access token (BR-03). Giữ nguyên tên JWT, không map sang claim type dài của .NET.</summary>
public static class JwtClaimNames
{
    public const string Subject = "sub";
    public const string Email = "email";
    public const string Name = "name";
    public const string Role = "role";
}
