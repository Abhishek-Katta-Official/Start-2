using Matrimony.Matching.DTOs.Responses;

namespace Matrimony.Matching.BusinessLogicServices.Interfaces;

public interface IMatchRecalculationService
{
    Task<int> RecalculateForAsync(Guid memberUserId, CancellationToken cancellationToken);

    Task<MatchRecalculationResponse> RecalculateAllAsync(CancellationToken cancellationToken);
}
