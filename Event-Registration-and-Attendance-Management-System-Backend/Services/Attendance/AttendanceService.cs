using SEvent.Common.Auth;
using SEvent.Common.Errors;
using SEvent.Dtos.Attendance;
using SEvent.Entities;
using SEvent.Repositories.Attendance;

namespace SEvent.Services.Attendance;

public sealed class AttendanceService(IAttendanceRepository attendance, ICurrentUser currentUser, TimeProvider time)
    : IAttendanceService
{
    // FR-ST-03: cửa sổ check-in mở 30 phút trước giờ bắt đầu phiên
    private static readonly TimeSpan CheckInOpensBefore = TimeSpan.FromMinutes(30);

    public async Task<CheckInResultDto> CheckInAsync(int sessionId, CheckInRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);

        var session = await FindSessionAsync(sessionId, ct);
        await EnsureStaffAsync(session, ct);

        // BR-28: tìm theo mã đăng ký hoặc email, chỉ trong phiên đang chọn
        var keyword = request.Keyword!.Trim();
        var registrationId = await attendance.FindForCheckInAsync(
                sessionId, keyword.ToUpperInvariant(), keyword.ToLowerInvariant(), ct)
            ?? throw AppException.NotFound("Không tìm thấy lượt đăng ký này trong phiên.");

        // Khóa lượt đăng ký rồi đọc lại trạng thái: 2 lần check-in cùng lúc chạy lần lượt, lần sau thấy Attended (BR-27)
        return await attendance.InTransactionAsync(
            async () =>
            {
                var registration = await attendance.LockRegistrationAsync(registrationId, ct);
                if (!CheckIn(session, registration, request.Note))
                {
                    // FR-ST-03 3c: đã check-in thì báo thời điểm cũ, không ghi lại
                    return Result(registration, alreadyCheckedIn: true);
                }

                // Đổi trạng thái + lịch sử trong cùng transaction (BR-27)
                await attendance.SaveChangesAsync(ct);
                return Result(registration, alreadyCheckedIn: false);
            },
            ct);
    }

    /// <summary>Áp quy tắc check-in lên lượt đã khóa; <c>false</c> nếu lượt đã <c>Attended</c> từ trước (không đổi gì).</summary>
    private bool CheckIn(AttendanceSessionInfo session, Registration registration, string? requestNote)
    {
        // BR-28, FR-ST-03 3e: Staff không tự check-in lượt đăng ký của chính mình
        if (registration.ParticipantId == currentUser.Id)
        {
            throw NotAllowed("Không thể tự check-in lượt đăng ký của chính mình.");
        }

        var now = time.GetUtcNow();
        switch (registration.Status)
        {
            case RegistrationStatus.Attended:
                return false;

            case RegistrationStatus.Waitlisted:
                throw NotAllowed("Lượt đăng ký đang ở danh sách chờ, chưa được xác nhận chỗ.");

            case RegistrationStatus.Cancelled:
                throw NotAllowed("Lượt đăng ký đã bị hủy.");

            case RegistrationStatus.Absent:
                // BR-30: sửa nhầm vắng khi sự kiện chưa Completed, bắt buộc ghi chú
                EnsureNotCompleted(session, ErrorCodes.CheckinNotAllowed, "check-in");
                var note = requestNote?.Trim();
                if (string.IsNullOrEmpty(note))
                {
                    throw new AppException(ErrorCodes.ValidationFailed, "Dữ liệu không hợp lệ.",
                        new Dictionary<string, string[]> { ["note"] = ["Cần ghi chú lý do khi sửa vắng thành có mặt."] });
                }

                MarkAttended(registration, note, now);
                return true;

            default:
                // FR-ST-03 3a: chỉ trong cửa sổ từ 30 phút trước startAt đến endAt
                EnsureNotCompleted(session, ErrorCodes.CheckinNotAllowed, "check-in");
                if (now < session.StartAt - CheckInOpensBefore || now > session.EndAt)
                {
                    throw NotAllowed("Ngoài giờ check-in: chỉ check-in từ 30 phút trước giờ bắt đầu đến khi phiên kết thúc.");
                }

                MarkAttended(registration, note: null, now);
                return true;
        }
    }

    public async Task<FinalizeResultDto> FinalizeAsync(int sessionId, CancellationToken ct)
    {
        var session = await FindSessionAsync(sessionId, ct);
        await EnsureStaffAsync(session, ct);

        // BR-30: sự kiện Completed thì dữ liệu điểm danh bị khóa
        EnsureNotCompleted(session, ErrorCodes.InvalidState, "chốt điểm danh");

        // BR-29, FR-ST-04 1a: chỉ sau giờ kết thúc phiên
        var now = time.GetUtcNow();
        if (now < session.EndAt)
        {
            throw new AppException(ErrorCodes.InvalidState, "Phiên chưa kết thúc, chưa chốt điểm danh được.");
        }

        // BR-29: mọi lượt Confirmed → Absent, ghi lịch sử từng lượt; bấm lại (kể cả 2 lần cùng lúc) thì không còn lượt nào
        return await attendance.InTransactionAsync(
            async () =>
            {
                var confirmed = await attendance.LockConfirmedAsync(sessionId, ct);
                foreach (var registration in confirmed)
                {
                    ChangeStatus(registration, RegistrationStatus.Absent, note: null, now);
                }

                await attendance.SaveChangesAsync(ct);
                return new FinalizeResultDto(confirmed.Count);
            },
            ct);
    }

    public async Task<AttendanceSummaryDto> GetSummaryAsync(int sessionId, CancellationToken ct)
    {
        var session = await FindSessionAsync(sessionId, ct);

        // BR-04: Admin, Organiser chủ sự kiện, Staff của sự kiện, Speaker của phiên
        var allowed = currentUser.IsAdmin
            || (currentUser.IsInRole(Role.Organiser) && session.OrganiserId == currentUser.Id)
            || (currentUser.IsInRole(Role.Staff) && await attendance.IsStaffOfEventAsync(session.EventId, currentUser.Id, ct))
            || (currentUser.IsInRole(Role.Speaker) && await attendance.IsSpeakerOfSessionAsync(sessionId, currentUser.Id, ct));
        if (!allowed)
        {
            throw AppException.Forbidden();
        }

        var c = await attendance.CountAsync(sessionId, ct);

        // BR mục 10, report-spec mục 3: tỷ lệ có mặt = Attended / (Attended + Absent), 0–1, làm tròn 4 chữ số nửa xa số 0
        var denominator = c.Attended + c.Absent;
        decimal? rate = denominator == 0
            ? null
            : Math.Round((decimal)c.Attended / denominator, 4, MidpointRounding.AwayFromZero);

        return new AttendanceSummaryDto(sessionId, c.Capacity, c.Confirmed, c.Attended, c.Absent, c.Waitlisted, c.Cancelled, rate);
    }

    public async Task<IReadOnlyList<StaffSessionDto>> ListMyStaffSessionsAsync(CancellationToken ct)
    {
        var sessions = await attendance.ListStaffSessionsAsync(currentUser.Id, ct);
        var now = time.GetUtcNow();

        // FR-ST-01 bước 2: đang diễn ra lên đầu, rồi sắp tới (gần nhất trước), cuối cùng là đã qua (mới qua trước)
        return sessions
            .OrderBy(s => s.StartAt <= now && now < s.EndAt ? 0 : s.StartAt > now ? 1 : 2)
            .ThenBy(s => s.EndAt <= now ? -s.EndAt.UtcTicks : s.StartAt.UtcTicks)
            .ThenBy(s => s.SessionId)
            .ToList();
    }

    private void MarkAttended(Registration registration, string? note, DateTimeOffset now)
    {
        ChangeStatus(registration, RegistrationStatus.Attended, note, now);
        registration.CheckInAt = now;
    }

    private void ChangeStatus(Registration registration, RegistrationStatus to, string? note, DateTimeOffset now)
    {
        // BR-27: ghi lịch sử với Staff thực hiện
        registration.StatusHistory.Add(new RegistrationStatusHistory
        {
            FromStatus = registration.Status,
            ToStatus = to,
            ChangedById = currentUser.Id,
            ChangedAt = now,
            Note = note,
        });
        registration.Status = to;
        registration.UpdatedAt = now;
    }

    private async Task<AttendanceSessionInfo> FindSessionAsync(int sessionId, CancellationToken ct) =>
        await attendance.FindSessionAsync(sessionId, ct) ?? throw AppException.NotFound("Không tìm thấy phiên.");

    private async Task EnsureStaffAsync(AttendanceSessionInfo session, CancellationToken ct)
    {
        // BR-04, ma trận quyền: chỉ Staff được gán vào sự kiện mới check-in/chốt điểm danh (Admin không check-in)
        if (!await attendance.IsStaffOfEventAsync(session.EventId, currentUser.Id, ct))
        {
            throw AppException.Forbidden("Bạn không được gán làm Staff của sự kiện này.");
        }
    }

    private static void EnsureNotCompleted(AttendanceSessionInfo session, string errorCode, string action)
    {
        // BR-30: sự kiện Completed thì dữ liệu điểm danh bị khóa
        if (session.EventStatus == EventStatus.Completed)
        {
            throw new AppException(errorCode, $"Sự kiện đã kết thúc, dữ liệu điểm danh đã khóa, không {action} được.");
        }
    }

    private static AppException NotAllowed(string message) => new(ErrorCodes.CheckinNotAllowed, message);

    private static CheckInResultDto Result(Registration r, bool alreadyCheckedIn) =>
        new(r.Id, r.Code, r.Participant.FullName, r.Participant.Email, r.Status, r.CheckInAt, alreadyCheckedIn);
}
