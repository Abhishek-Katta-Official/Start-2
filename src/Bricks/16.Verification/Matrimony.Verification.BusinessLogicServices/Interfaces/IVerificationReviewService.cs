using Matrimony.Verification.DTOs.Requests;
using Matrimony.Verification.DTOs.Responses;

namespace Matrimony.Verification.BusinessLogicServices.Interfaces;

public interface IVerificationReviewService
{
    Task<IReadOnlyList<VerificationQueueItemResponse>> ListQueueAsync(Guid staffUserId, CancellationToken cancellationToken);

    Task<VerificationReviewCaseResponse> OpenAsync(Guid staffUserId, Guid caseId, CancellationToken cancellationToken);

    Task<VerificationReviewCaseResponse> ClaimAsync(Guid staffUserId, Guid caseId, CancellationToken cancellationToken);

    Task<VerificationEvidenceContent> OpenEvidenceAsync(Guid staffUserId, Guid caseId, Guid evidenceId, CancellationToken cancellationToken);

    Task<VerificationReviewCaseResponse> DecideAsync(Guid staffUserId, Guid caseId, DecideVerificationRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyList<VerificationAuditEntryResponse>> ListAuditAsync(Guid staffUserId, Guid caseId, CancellationToken cancellationToken);
}
