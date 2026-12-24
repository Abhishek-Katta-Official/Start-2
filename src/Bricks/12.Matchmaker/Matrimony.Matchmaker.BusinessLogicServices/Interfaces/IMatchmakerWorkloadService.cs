using Matrimony.Matchmaker.DTOs.Requests;
using Matrimony.Matchmaker.DTOs.Responses;

namespace Matrimony.Matchmaker.BusinessLogicServices.Interfaces;

public interface IMatchmakerWorkloadService
{
    Task<IReadOnlyList<MatchmakerWorkloadResponse>> ListAsync(Guid staffUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MatchmakerWorkloadResponse>> ChangeCapacityAsync(Guid staffUserId, Guid matchmakerId, ChangeCapacityRequest request, CancellationToken cancellationToken);
}
