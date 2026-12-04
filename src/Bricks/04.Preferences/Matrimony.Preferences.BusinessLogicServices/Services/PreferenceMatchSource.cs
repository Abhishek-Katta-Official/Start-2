using Matrimony.Preferences.BusinessLogicServices.Helpers;
using Matrimony.Preferences.BusinessLogicServices.Mappers;
using Matrimony.Preferences.Domain.Repositories;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Preferences.BusinessLogicServices.Services;

public sealed class PreferenceMatchSource(IPartnerPreferenceRepository repository, PreferenceClock clock) : IMatchPreferenceSource
{
    public async Task<MatchPreferenceSnapshot?> FindAsync(Guid userId, CancellationToken cancellationToken) =>
        await repository.FindByOwnerAsync(userId, cancellationToken) is { } preference && preference.IsInEffect(clock.Now) ? preference.MapToMatchSnapshot() : null;

    public async Task<IReadOnlyList<MatchPreferenceSnapshot>> ListAsync(CancellationToken cancellationToken) =>
        (await repository.ListInEffectAsync(clock.Now, cancellationToken)).Select(preference => preference.MapToMatchSnapshot()).ToList();
}
