using System.Globalization;
using SEvent.Common.Auth;
using SEvent.Common.Errors;
using SEvent.Dtos.Certificates;
using SEvent.Entities;
using SEvent.Models;
using SEvent.Repositories;

namespace SEvent.Services;

public sealed class CertificateService(
    ICertificateRepository certificates, AppDbContext db, ICurrentUser currentUser, TimeProvider time) : ICertificateService
{
    // Năm trong số chứng nhận theo giờ Việt Nam (api-contract.md mục 1.3)
    private static readonly TimeSpan VietnamOffset = TimeSpan.FromHours(7);

    /// <summary>BR-36: số chứng nhận <c>SEV-{năm cấp}-{id 6 chữ số}</c>, ví dụ <c>SEV-2026-000123</c>.</summary>
    public static string FormatNumber(int id, DateTimeOffset issuedAt) =>
        string.Create(CultureInfo.InvariantCulture, $"SEV-{issuedAt.ToOffset(VietnamOffset).Year}-{id:D6}");

    public async Task<EligibilityDto> GetEligibilityAsync(int eventId, EligibilityQuery query, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(query);

        var ev = await FindOwnedEventAsync(eventId, ct);
        var completed = ev.Status == EventStatus.Completed;

        var page = await certificates.ListEligibilityAsync(eventId, completed, query, ct);
        var eligibleCount = completed ? await certificates.CountAttendeesAsync(eventId, ct) : 0;
        var issuedCount = await certificates.CountCertificatesAsync(eventId, ct);

        return new EligibilityDto(
            eventId, ev.Status, eligibleCount, issuedCount, page.Items, page.Page, page.PageSize, page.TotalCount, page.TotalPages);
    }

    public async Task<IssueCertificatesResult> IssueAsync(int eventId, CancellationToken ct)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(ct);

        // Khóa hàng sự kiện: 2 request cấp cùng lúc chạy lần lượt, request sau thấy người đã có chứng nhận
        var ev = await certificates.LockEventAsync(eventId, ct) ?? throw EventNotFound();
        currentUser.EnsureOwnerOrAdmin(ev.OrganiserId);

        // BR-35: chỉ cấp khi sự kiện Completed
        if (ev.Status != EventStatus.Completed)
        {
            throw new AppException(ErrorCodes.InvalidState, "Chỉ cấp chứng nhận khi sự kiện đã hoàn thành.");
        }

        // BR-34, BR-35: người có ≥ 1 lượt Attended mà chưa có chứng nhận; unique (event_id, participant_id) là lưới an toàn
        var participantIds = await certificates.GetAttendeesWithoutCertificateAsync(eventId, ct);
        var now = time.GetUtcNow();
        await certificates.AddRangeAsync(
            participantIds.Select(id => new Certificate { EventId = eventId, ParticipantId = id, IssuedAt = now }), ct);
        await transaction.CommitAsync(ct);

        return new IssueCertificatesResult(participantIds.Count);
    }

    public async Task<IReadOnlyList<MyCertificateDto>> ListMineAsync(CancellationToken ct)
    {
        var rows = await certificates.ListByParticipantAsync(currentUser.Id, ct);
        return rows
            .Select(r => new MyCertificateDto(
                r.Id, FormatNumber(r.Id, r.IssuedAt), r.EventId, r.EventName, OrganizationOf(r), r.IssuedAt))
            .ToList();
    }

    public async Task<CertificateDetailDto> GetAsync(int id, CancellationToken ct)
    {
        var row = await certificates.FindAsync(id, ct) ?? throw AppException.NotFound("Không tìm thấy chứng nhận.");

        // BR-36: chỉ chủ chứng nhận, Organiser của sự kiện và Admin xem được
        if (!currentUser.IsAdmin && currentUser.Id != row.ParticipantId && currentUser.Id != row.OrganiserId)
        {
            throw AppException.Forbidden();
        }

        return new CertificateDetailDto(
            row.Id,
            FormatNumber(row.Id, row.IssuedAt),
            row.ParticipantName,
            row.EventId,
            row.EventName,
            OrganizationOf(row),
            row.EventStartAt,
            row.EventEndAt,
            row.IssuedAt);
    }

    // BR-04: không tồn tại → 404, không phải chủ sự kiện → 403, Admin vượt qua
    private async Task<CertificateEventInfo> FindOwnedEventAsync(int eventId, CancellationToken ct)
    {
        var ev = await certificates.FindEventAsync(eventId, ct) ?? throw EventNotFound();
        currentUser.EnsureOwnerOrAdmin(ev.OrganiserId);
        return ev;
    }

    // Đơn vị tổ chức; Organiser chưa nhập đơn vị thì dùng họ tên
    private static string OrganizationOf(CertificateRow row) =>
        string.IsNullOrWhiteSpace(row.Organization) ? row.OrganiserName : row.Organization;

    private static AppException EventNotFound() => AppException.NotFound("Không tìm thấy sự kiện.");
}
