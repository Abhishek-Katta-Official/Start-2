using Matrimony.Preferences.BusinessLogicServices.Mappers;
using Matrimony.Preferences.Domain.Repositories;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Preferences.BusinessLogicServices.Services;

public sealed class PreferenceMatchSource(IPartnerPreferenceRepository repository) : IMatchPreferenceSource
{
    public async Task<MatchPreferenceSnapshot?> FindAsync(Guid userId, CancellationToken cancellationToken) =>
        (await repository.FindByOwnerAsync(userId, cancellationToken))?.MapToMatchSnapshot();

    public async Task<IReadOnlyList<MatchPreferenceSnapshot>> ListAsync(CancellationToken cancellationToken) =>
        (await repository.ListAsync(cancellationToken)).Select(preference => preference.MapToMatchSnapshot()).ToList();
}
