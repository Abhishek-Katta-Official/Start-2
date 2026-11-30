using Matrimony.Matchmaker.DTOs.Responses;

namespace Matrimony.Matchmaker.BusinessLogicServices.Interfaces;

public interface IMatchmakerStaffService
{
    Task<MatchmakerStaffResponse> CreateAsync(CancellationToken cancellationToken);

    Task<MatchmakerStaffResponse?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<MatchmakerStaffResponse>> ListAsync(CancellationToken cancellationToken);

    Task<MatchmakerStaffStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken);
}
