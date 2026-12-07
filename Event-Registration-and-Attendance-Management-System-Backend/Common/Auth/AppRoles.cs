using SEvent.Entities;

namespace SEvent.Common.Auth;

/// <summary>Tên role dùng trong <c>[Authorize(Roles = ...)]</c>, khớp enum <see cref="Role"/> và claim <c>role</c> của JWT.</summary>
public static class AppRoles
{
    public const string Admin = nameof(Role.Admin);
    public const string Organiser = nameof(Role.Organiser);
    public const string Staff = nameof(Role.Staff);
    public const string Speaker = nameof(Role.Speaker);
    public const string Participant = nameof(Role.Participant);

    public const string AdminOrOrganiser = Admin + "," + Organiser;
}
