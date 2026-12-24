using Matrimony.Matching.DTOs.Responses;

namespace Matrimony.Matching.BusinessLogicServices.Interfaces;

public interface IMatchRecommendationService
{
    Task<IReadOnlyList<MatchRecommendationResponse>> ListTodayAsync(Guid memberUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MatchRecommendationResponse>> ListTodayForStaffAsync(Guid staffUserId, Guid memberUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MatchRecommendationResponse>> DismissAsync(Guid memberUserId, Guid candidateUserId, CancellationToken cancellationToken);
}
