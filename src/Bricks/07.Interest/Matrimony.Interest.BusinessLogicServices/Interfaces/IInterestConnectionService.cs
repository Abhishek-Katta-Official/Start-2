using Matrimony.Interest.Domain.Values;
using Matrimony.Interest.DTOs.Requests;
using Matrimony.Interest.DTOs.Responses;

namespace Matrimony.Interest.BusinessLogicServices.Interfaces;

public interface IInterestConnectionService
{
    Task<IReadOnlyList<InterestConnectionResponse>> ListAsync(InterestActor actor, CancellationToken cancellationToken);

    Task<InterestConnectionResponse> FindAsync(InterestActor actor, Guid connectionId, CancellationToken cancellationToken);

    Task<InterestConnectionResponse> CloseAsync(InterestActor actor, Guid connectionId, InterestReasonRequest request, CancellationToken cancellationToken);
}
