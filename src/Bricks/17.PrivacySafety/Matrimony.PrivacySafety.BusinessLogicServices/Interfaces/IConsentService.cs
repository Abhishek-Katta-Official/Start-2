using Matrimony.PrivacySafety.DTOs.Requests;
using Matrimony.PrivacySafety.DTOs.Responses;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Interfaces;

public interface IConsentService
{
    Task<IReadOnlyList<ConsentPurposeResponse>> ListPurposesAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<ConsentRecordResponse>> ListAsync(Guid subjectUserId, CancellationToken cancellationToken);

    Task<ConsentRecordResponse> CaptureAsync(Guid actorUserId, Guid subjectUserId, CaptureConsentRequest request, CancellationToken cancellationToken);

    Task<ConsentRecordResponse> WithdrawAsync(Guid userId, Guid recordId, CancellationToken cancellationToken);

    Task<ConsentPurposeResponse> PublishTextAsync(Guid actorUserId, string purposeCode, PublishConsentTextRequest request, CancellationToken cancellationToken);
}
