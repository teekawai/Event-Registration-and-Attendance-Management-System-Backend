using SEvent.Common.Auth;
using SEvent.Common.Codes;
using SEvent.Common.Errors;
using SEvent.Dtos.Staffing;
using SEvent.Entities;
using SEvent.Repositories.Staffing;

namespace SEvent.Services.Staffing;

public sealed class StaffingService(IStaffingRepository staffing, ICurrentUser currentUser, TimeProvider time) : IStaffingService
{
    public async Task<IReadOnlyList<AssignedPersonDto>> ListStaffAsync(int eventId, CancellationToken ct)
    {
        await EnsureEventOwnerAsync(eventId, ct);
        return await staffing.ListStaffAsync(eventId, ct);
    }

    public async Task<AssignResultDto> AssignStaffAsync(int eventId, AssignPersonRequest request, CancellationToken ct)
    {
        await EnsureEventOwnerAsync(eventId, ct);
        return await AssignAsync(
            request,
            Role.Staff,
            userId => staffing.IsStaffAsync(eventId, userId, ct),
            user => staffing.AddStaff(new EventStaff { EventId = eventId, User = user }),
            "Người này đã được gán làm Staff của sự kiện.",
            ct);
    }

    public async Task RemoveStaffAsync(int eventId, int userId, CancellationToken ct)
    {
        await EnsureEventOwnerAsync(eventId, ct);

        // BR-07: gỡ chỉ xóa phân công, không xóa tài khoản, không bỏ role
        if (!await staffing.RemoveStaffAsync(eventId, userId, ct))
        {
            throw AppException.NotFound("Người này không phải Staff của sự kiện.");
        }
    }

    public async Task<IReadOnlyList<AssignedPersonDto>> ListSpeakersAsync(int sessionId, CancellationToken ct)
    {
        await EnsureSessionOwnerAsync(sessionId, ct);
        return await staffing.ListSpeakersAsync(sessionId, ct);
    }

    public async Task<AssignResultDto> AssignSpeakerAsync(int sessionId, AssignPersonRequest request, CancellationToken ct)
    {
        await EnsureSessionOwnerAsync(sessionId, ct);
        return await AssignAsync(
            request,
            Role.Speaker,
            userId => staffing.IsSpeakerAsync(sessionId, userId, ct),
            user => staffing.AddSpeaker(new SessionSpeaker { SessionId = sessionId, User = user }),
            "Người này đã được gán làm Speaker của phiên.",
            ct);
    }

    public async Task RemoveSpeakerAsync(int sessionId, int userId, CancellationToken ct)
    {
        await EnsureSessionOwnerAsync(sessionId, ct);

        // BR-07: gỡ chỉ xóa phân công, không xóa tài khoản, không bỏ role
        if (!await staffing.RemoveSpeakerAsync(sessionId, userId, ct))
        {
            throw AppException.NotFound("Người này không phải Speaker của phiên.");
        }
    }

    public async Task<IReadOnlyList<SpeakerSessionDto>> ListMySpeakerSessionsAsync(CancellationToken ct) =>
        await staffing.ListSpeakerSessionsAsync(currentUser.Id, ct);

    /// <summary>BR-07, BR-08: gán theo email, tạo tài khoản chưa kích hoạt nếu chưa có, cấp mã kích hoạt mới nếu chưa kích hoạt và được phép.</summary>
    private async Task<AssignResultDto> AssignAsync(
        AssignPersonRequest request,
        Role role,
        Func<int, Task<bool>> isAssigned,
        Action<User> assign,
        string duplicateMessage,
        CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);

        // BR-01: email so chữ thường
        var email = request.Email!.Trim().ToLowerInvariant();
        var user = await staffing.FindUserForUpdateAsync(email, ct);
        var created = user is null;

        if (user is null)
        {
            // FR-OR-04 4a, FR-OR-05 2c: email chưa có tài khoản thì bắt buộc họ tên
            var fullName = request.FullName?.Trim();
            if (string.IsNullOrEmpty(fullName) || fullName.Length < 2)
            {
                throw new AppException(ErrorCodes.ValidationFailed, "Dữ liệu không hợp lệ.",
                    new Dictionary<string, string[]> { ["fullName"] = ["Email chưa có tài khoản: cần nhập họ tên (2–100 ký tự)."] });
            }

            // BR-07, A4: tài khoản cá nhân chưa kích hoạt, Organiser không đặt mật khẩu
            user = new User
            {
                Email = email,
                FullName = fullName,
                Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim(),
                Organization = string.IsNullOrWhiteSpace(request.Organization) ? null : request.Organization.Trim(),
                CreatedAt = time.GetUtcNow(),
            };
            user.Roles.Add(new UserRole { Role = Role.Participant });
            staffing.AddUser(user);
        }
        else
        {
            // FR-OR-04 3a, FR-OR-05 2a (A1): Admin/Organiser không làm Staff/Speaker
            if (user.Roles.Any(r => r.Role is Role.Admin or Role.Organiser))
            {
                throw AppException.Conflict("Email thuộc tài khoản Admin hoặc Organiser, không gán được.", "email");
            }

            // FR-OR-04 3b, FR-OR-05 2b
            if (await isAssigned(user.Id))
            {
                throw AppException.Conflict(duplicateMessage, "email");
            }
        }

        // BR-07: thêm role nếu chưa có, không sửa hồ sơ của tài khoản đã có
        if (user.Roles.All(r => r.Role != role))
        {
            user.Roles.Add(new UserRole { Role = role });
        }

        // BR-08: tài khoản chưa kích hoạt nhận mã mới thay mã cũ khi được phép cấp lại; chỉ lưu hash, trả nguyên văn 1 lần
        string? activationCode = null;
        if (!user.IsActivated && (created || await CanReissueCodeAsync(user.Id, ct)))
        {
            activationCode = CodeGenerator.Generate();
            user.ActivationCodeHash = ActivationCodeHasher.Hash(activationCode);
        }

        assign(user);

        // Tài khoản, role, mã kích hoạt và phân công lưu trong 1 lần SaveChanges (1 transaction);
        // khóa chính (event/session, user) và unique email là lưới an toàn khi 2 request cùng lúc
        await staffing.SaveChangesAsync(ct);

        return new AssignResultDto(
            user.Id, user.Email, user.FullName, user.Phone, user.Organization, user.IsActivated, created, activationCode);
    }

    /// <summary>
    /// BR-08: cấp lại mã cho tài khoản chưa kích hoạt đã có chỉ khi người gán là Admin (đường lấy lại mã khi mất),
    /// hoặc tài khoản còn ít nhất 1 lượt đăng ký/phân công và mọi liên kết đều thuộc sự kiện của Organiser đang gán.
    /// Tài khoản không còn liên kết nào (ví dụ người mời đã gỡ) thì chỉ Admin cấp lại: không biết ai đã mời, nên Organiser
    /// khác không được lấy mã mới, kích hoạt thay chủ email và vô hiệu mã người đó đã nhận (#191).
    /// </summary>
    private async Task<bool> CanReissueCodeAsync(int userId, CancellationToken ct) =>
        currentUser.IsAdmin
        || (await staffing.HasAnyLinkAsync(userId, ct)
            && !await staffing.HasLinksOutsideOrganiserAsync(userId, currentUser.Id, ct));

    private async Task EnsureEventOwnerAsync(int eventId, CancellationToken ct)
    {
        var ownerId = await staffing.FindEventOrganiserIdAsync(eventId, ct)
            ?? throw AppException.NotFound("Không tìm thấy sự kiện.");

        // BR-04: Organiser chủ sự kiện hoặc Admin
        currentUser.EnsureOwnerOrAdmin(ownerId);
    }

    private async Task EnsureSessionOwnerAsync(int sessionId, CancellationToken ct)
    {
        var ownerId = await staffing.FindSessionOrganiserIdAsync(sessionId, ct)
            ?? throw AppException.NotFound("Không tìm thấy phiên.");

        // BR-04: Organiser chủ sự kiện chứa phiên hoặc Admin
        currentUser.EnsureOwnerOrAdmin(ownerId);
    }
}
