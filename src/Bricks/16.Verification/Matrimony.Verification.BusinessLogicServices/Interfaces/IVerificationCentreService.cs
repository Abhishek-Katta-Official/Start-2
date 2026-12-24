using Matrimony.Verification.Domain.Values;
using Matrimony.Verification.DTOs.Requests;
using Matrimony.Verification.DTOs.Responses;

namespace Matrimony.Verification.BusinessLogicServices.Interfaces;

public interface IVerificationCentreService
{
    Task<VerificationCentreResponse> OpenAsync(Guid memberUserId, CancellationToken cancellationToken);

    Task<VerificationCaseResponse> RequestAsync(VerificationActor actor, RequestVerificationRequest request, CancellationToken cancellationToken);

    Task<VerificationCaseResponse> AddEvidenceAsync(VerificationActor actor, Guid caseId, VerificationUpload upload, CancellationToken cancellationToken);

    Task<VerificationCaseResponse> RemoveEvidenceAsync(VerificationActor actor, Guid caseId, Guid evidenceId, CancellationToken cancellationToken);

    Task<VerificationCaseResponse> SubmitAsync(VerificationActor actor, Guid caseId, CancellationToken cancellationToken);

    Task<VerificationCaseResponse> WithdrawAsync(VerificationActor actor, Guid caseId, CancellationToken cancellationToken);

    Task<VerificationCaseResponse> AppealAsync(VerificationActor actor, Guid caseId, AppealVerificationRequest request, CancellationToken cancellationToken);
}
