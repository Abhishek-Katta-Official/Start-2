using Matrimony.Matchmaker.DTOs.Responses;

namespace Matrimony.Matchmaker.BusinessLogicServices.Interfaces;

public interface IMatchmakerStaffService
{
    Task<MatchmakerStaffResponse?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<MatchmakerStaffResponse>> ListActiveAsync(Guid? branchId, CancellationToken cancellationToken);

    Task<MatchmakerStaffResponse?> FindByUserAsync(Guid userId, CancellationToken cancellationToken);

    Task<MatchmakerStaffStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken);
}
