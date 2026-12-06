using Matrimony.PrivacySafety.DTOs.Requests;
using Matrimony.PrivacySafety.DTOs.Responses;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Interfaces;

public interface IModerationService
{
    Task<IReadOnlyList<ModerationCaseResponse>> ListQueueAsync(string? status, CancellationToken cancellationToken);

    Task<ModerationCaseDetailResponse> OpenAsync(Guid actorUserId, Guid caseId, CancellationToken cancellationToken);

    Task<ModerationCaseResponse> AssignAsync(Guid actorUserId, Guid caseId, AssignModerationCaseRequest request, CancellationToken cancellationToken);

    Task<ModerationCaseResponse> AddNoteAsync(Guid actorUserId, Guid caseId, AddModerationNoteRequest request, CancellationToken cancellationToken);

    Task<ModerationCaseResponse> TakeActionAsync(Guid actorUserId, Guid caseId, TakeModerationActionRequest request, CancellationToken cancellationToken);
}
