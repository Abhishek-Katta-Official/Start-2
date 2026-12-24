using Matrimony.Matching.DTOs.Requests;
using Matrimony.Matching.DTOs.Responses;

namespace Matrimony.Matching.BusinessLogicServices.Interfaces;

public interface IMatchOverrideService
{
    Task<MatchOverrideResponse> AddAsync(Guid matchmakerUserId, MatchOverrideRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyList<MatchOverrideResponse>> ListForMemberAsync(Guid staffUserId, Guid memberUserId, CancellationToken cancellationToken);

    Task RemoveAsync(Guid staffUserId, Guid id, CancellationToken cancellationToken);
}
