using Matrimony.Matching.Domain.Entities;
using Matrimony.Matching.Domain.Repositories;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Matching.BusinessLogicServices.Helpers;

public sealed class MatchPoolLoader(IMatchProfileSource profiles, IMatchPreferenceSource preferences, IMatchScoringSettingsRepository settings)
{
    public async Task<MatchPool> LoadAsync(CancellationToken cancellationToken)
    {
        var published = await profiles.ListPublishedAsync(cancellationToken);
        var stated = await preferences.ListAsync(cancellationToken);
        var current = await settings.FindCurrentAsync(cancellationToken) ?? MatchScoringSettings.CreateDefault();
        return new MatchPool(published, stated.ToDictionary(preference => preference.UserId), current);
    }
}
