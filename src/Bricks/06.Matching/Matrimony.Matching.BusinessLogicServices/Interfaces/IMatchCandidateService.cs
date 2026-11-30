using Matrimony.Matching.DTOs.Responses;

namespace Matrimony.Matching.BusinessLogicServices.Interfaces;

public interface IMatchCandidateService
{
    Task<MatchCandidateResponse> CreateAsync(CancellationToken cancellationToken);

    Task<MatchCandidateResponse?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<MatchCandidateResponse>> ListAsync(CancellationToken cancellationToken);

    Task<MatchCandidateStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken);
}
