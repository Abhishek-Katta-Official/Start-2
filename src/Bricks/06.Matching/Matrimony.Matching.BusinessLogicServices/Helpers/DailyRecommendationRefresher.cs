using Matrimony.Matching.BusinessLogicServices.Interfaces;
using Matrimony.Matching.Domain.Repositories;
using Matrimony.SharedKernel.Extensions;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Matching.BusinessLogicServices.Helpers;

public sealed class DailyRecommendationRefresher(
    IMatchPreferenceSource preferences,
    IMatchScoringSettingsRepository settings,
    IMatchRecommendationRepository recommendations,
    IMatchRecalculationService recalculation,
    TimeProvider timeProvider)
{
    public async Task EnsureFreshAsync(MatchProfileSnapshot member, CancellationToken cancellationToken)
    {
        var preference = await preferences.FindAsync(member.UserId, cancellationToken);
        var current = await settings.FindCurrentAsync(cancellationToken);
        var calculatedOn = await recommendations.FindLatestCalculationOnAsync(member.UserId, timeProvider.GetUtcNow().ToDateOnly(), cancellationToken);
        if (IsStale(calculatedOn, member.UpdatedOn, preference?.UpdatedOn, current?.UpdatedOn))
        {
            await recalculation.RecalculateForAsync(member.UserId, cancellationToken);
        }
    }

    private static bool IsStale(DateTimeOffset? calculatedOn, params DateTimeOffset?[] changes) =>
        calculatedOn is null || changes.Any(changedOn => changedOn > calculatedOn);
}
