using Matrimony.Matching.DTOs.Requests;
using Matrimony.Matching.DTOs.Responses;

namespace Matrimony.Matching.BusinessLogicServices.Interfaces;

public interface IMatchScoringSettingsService
{
    Task<MatchScoringSettingsResponse> ReadAsync(CancellationToken cancellationToken);

    Task<MatchScoringSettingsResponse> UpdateAsync(MatchScoringSettingsRequest request, CancellationToken cancellationToken);
}
