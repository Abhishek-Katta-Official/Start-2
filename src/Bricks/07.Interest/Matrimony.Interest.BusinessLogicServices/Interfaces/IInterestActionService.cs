using Matrimony.Interest.Domain.Values;
using Matrimony.Interest.DTOs.Requests;
using Matrimony.Interest.DTOs.Responses;

namespace Matrimony.Interest.BusinessLogicServices.Interfaces;

public interface IInterestActionService
{
    Task<InterestDetailResponse> SendAsync(InterestActor actor, SendInterestRequest request, CancellationToken cancellationToken);

    Task<InterestDetailResponse> AcceptAsync(InterestActor actor, Guid interestId, InterestActionRequest? request, CancellationToken cancellationToken);

    Task<InterestDetailResponse> DeclineAsync(InterestActor actor, Guid interestId, InterestActionRequest? request, CancellationToken cancellationToken);

    Task<InterestDetailResponse> WithdrawAsync(InterestActor actor, Guid interestId, InterestActionRequest? request, CancellationToken cancellationToken);

    Task<InterestDetailResponse> RequestInformationAsync(InterestActor actor, Guid interestId, InterestActionRequest request, CancellationToken cancellationToken);

    Task<InterestDetailResponse> RespondInformationAsync(InterestActor actor, Guid interestId, InterestActionRequest request, CancellationToken cancellationToken);

    Task<InterestDetailResponse> RemindAsync(InterestActor actor, Guid interestId, CancellationToken cancellationToken);
}
