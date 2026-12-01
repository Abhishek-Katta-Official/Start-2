using Matrimony.Matching.BusinessLogicServices.Interfaces;
using Matrimony.Matching.BusinessLogicServices.Mappers;
using Matrimony.Matching.Domain.Entities;
using Matrimony.Matching.Domain.Repositories;
using Matrimony.Matching.DTOs.Requests;
using Matrimony.Matching.DTOs.Responses;

namespace Matrimony.Matching.BusinessLogicServices.Services;

public sealed class MatchScoringSettingsService(IMatchScoringSettingsRepository repository) : IMatchScoringSettingsService
{
    public async Task<MatchScoringSettingsResponse> ReadAsync(CancellationToken cancellationToken) =>
        (await repository.FindCurrentAsync(cancellationToken) ?? MatchScoringSettings.CreateDefault()).MapToResponse();

    public async Task<MatchScoringSettingsResponse> UpdateAsync(MatchScoringSettingsRequest request, CancellationToken cancellationToken)
    {
        var settings = await repository.FindCurrentAsync(cancellationToken) ?? repository.Add(MatchScoringSettings.CreateDefault());
        settings.Update(request.MapToWeights(), request.IsHoroscopeEnabled, request.DailyRecommendationLimit);
        await repository.SaveChangesAsync(cancellationToken);
        return settings.MapToResponse();
    }
}
