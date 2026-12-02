using Matrimony.Preferences.Domain.Entities;

namespace Matrimony.Preferences.Domain.Repositories;

public interface IPreferenceVersionRepository
{
    PreferenceVersion Add(PreferenceVersion version);

    Task<IReadOnlyList<PreferenceVersion>> ListAsync(Guid preferenceSetId, CancellationToken cancellationToken);

    Task<PreferenceVersion?> FindAsync(Guid preferenceSetId, int versionNumber, CancellationToken cancellationToken);

    Task<PreferenceVersion?> FindPublishedAsync(Guid preferenceSetId, CancellationToken cancellationToken);
}
