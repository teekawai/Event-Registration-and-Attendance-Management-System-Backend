using SEvent.Dtos.Certificates;

namespace SEvent.Services.Certificates;

public interface ICertificateService
{
    Task<EligibilityDto> GetEligibilityAsync(int eventId, EligibilityQuery query, CancellationToken ct);

    Task<IssueCertificatesResult> IssueAsync(int eventId, CancellationToken ct);

    Task<IReadOnlyList<MyCertificateDto>> ListMineAsync(CancellationToken ct);

    Task<CertificateDetailDto> GetAsync(int id, CancellationToken ct);
}
