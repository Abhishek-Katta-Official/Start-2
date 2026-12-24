using Matrimony.Matchmaker.DTOs.Responses;

namespace Matrimony.Matchmaker.BusinessLogicServices.Interfaces;

public interface IMatchmakerStaffService
{
    Task<MatchmakerListingResponse?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<MatchmakerListingResponse>> ListActiveAsync(Guid? branchId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MatchmakerStaffResponse>> ListRecordsAsync(CancellationToken cancellationToken);

    Task<MatchmakerStaffResponse?> FindByUserAsync(Guid userId, CancellationToken cancellationToken);

    Task<MatchmakerStaffStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken);
}
