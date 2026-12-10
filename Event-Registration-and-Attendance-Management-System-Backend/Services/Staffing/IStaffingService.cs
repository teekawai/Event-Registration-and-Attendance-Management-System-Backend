using SEvent.Dtos.Staffing;

namespace SEvent.Services.Staffing;

public interface IStaffingService
{
    Task<IReadOnlyList<AssignedPersonDto>> ListStaffAsync(int eventId, CancellationToken ct);

    Task<AssignResultDto> AssignStaffAsync(int eventId, AssignPersonRequest request, CancellationToken ct);

    Task RemoveStaffAsync(int eventId, int userId, CancellationToken ct);

    Task<IReadOnlyList<AssignedPersonDto>> ListSpeakersAsync(int sessionId, CancellationToken ct);

    Task<AssignResultDto> AssignSpeakerAsync(int sessionId, AssignPersonRequest request, CancellationToken ct);

    Task RemoveSpeakerAsync(int sessionId, int userId, CancellationToken ct);

    Task<IReadOnlyList<SpeakerSessionDto>> ListMySpeakerSessionsAsync(CancellationToken ct);
}
