using Matrimony.Interest.Domain.Values;
using Matrimony.Interest.DTOs.Responses;

namespace Matrimony.Interest.BusinessLogicServices.Interfaces;

public interface IInterestService
{
    Task<InterestInboxResponse> ListInboxAsync(InterestActor actor, CancellationToken cancellationToken);

    Task<InterestPageResponse> ListAsync(InterestActor actor, string? direction, string? status, int? page, int? pageSize, CancellationToken cancellationToken);

    Task<InterestSummaryResponse> SummarizeAsync(InterestActor actor, CancellationToken cancellationToken);

    Task<InterestDetailResponse> FindAsync(InterestActor actor, Guid interestId, CancellationToken cancellationToken);

    Task<IReadOnlyList<InterestHistoryResponse>> ListHistoryAsync(InterestActor actor, Guid interestId, CancellationToken cancellationToken);
}
