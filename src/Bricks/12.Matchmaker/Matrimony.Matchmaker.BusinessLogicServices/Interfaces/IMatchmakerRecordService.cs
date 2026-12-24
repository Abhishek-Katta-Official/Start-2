using Matrimony.Matchmaker.DTOs.Requests;
using Matrimony.Matchmaker.DTOs.Responses;
using Matrimony.Matchmaker.Domain.Enums;

namespace Matrimony.Matchmaker.BusinessLogicServices.Interfaces;

public interface IMatchmakerRecordService
{
    Task<IReadOnlyList<MatchmakerRecordResponse>> ListAsync(Guid staffUserId, Guid? branchId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MatchmakerRecordHistoryResponse>> ListHistoryAsync(Guid staffUserId, Guid matchmakerId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MatchmakerRecordResponse>> CreateAsync(Guid staffUserId, CreateMatchmakerRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyList<MatchmakerRecordResponse>> UpdateAsync(Guid staffUserId, Guid matchmakerId, UpdateMatchmakerRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyList<MatchmakerRecordResponse>> ChangeStatusAsync(Guid staffUserId, Guid matchmakerId, MatchmakerAction action, ChangeMatchmakerStatusRequest request, CancellationToken cancellationToken);
}
