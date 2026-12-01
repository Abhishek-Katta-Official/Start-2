using Matrimony.Interest.DTOs.Requests;
using Matrimony.Interest.DTOs.Responses;

namespace Matrimony.Interest.BusinessLogicServices.Interfaces;

public interface IInterestService
{
    Task<InterestInboxResponse> ListInboxAsync(Guid memberUserId, CancellationToken cancellationToken);

    Task<InterestInboxResponse> SendAsync(Guid memberUserId, Guid actorUserId, SendInterestRequest request, CancellationToken cancellationToken);

    Task<InterestInboxResponse> AcceptAsync(Guid memberUserId, Guid actorUserId, Guid interestId, CancellationToken cancellationToken);

    Task<InterestInboxResponse> DeclineAsync(Guid memberUserId, Guid actorUserId, Guid interestId, CancellationToken cancellationToken);

    Task<InterestInboxResponse> WithdrawAsync(Guid memberUserId, Guid actorUserId, Guid interestId, CancellationToken cancellationToken);

    Task<int> ExpireDueAsync(CancellationToken cancellationToken);

    Task<InterestRequestStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken);
}
