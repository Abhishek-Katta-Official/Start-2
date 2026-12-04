using Matrimony.Interest.DTOs.Requests;
using Matrimony.Interest.DTOs.Responses;

namespace Matrimony.Interest.BusinessLogicServices.Interfaces;

public interface IInterestModerationService
{
    Task<IReadOnlyList<InterestCaseResponse>> ListUnderReviewAsync(Guid staffUserId, CancellationToken cancellationToken);

    Task<InterestCaseResponse> HoldAsync(Guid staffUserId, Guid interestId, InterestReasonRequest request, CancellationToken cancellationToken);

    Task<InterestCaseResponse> ReviewAsync(Guid staffUserId, Guid interestId, InterestReviewRequest request, CancellationToken cancellationToken);

    Task<InterestCaseResponse> CancelAsync(Guid staffUserId, Guid interestId, InterestReasonRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyList<InterestAuditResponse>> ListAuditAsync(Guid? interestId, int? take, CancellationToken cancellationToken);

    Task<InterestRequestStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken);
}
