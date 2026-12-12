using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Enums;

namespace Matrimony.PrivacySafety.Domain.Repositories;

public interface IPrivacyPreferenceRepository
{
    void Add(PrivacyPreference preference);

    Task<PrivacyPreference?> FindAsync(Guid subjectUserId, CancellationToken cancellationToken);

    Task<IReadOnlyDictionary<Guid, AudienceVisibility>> ListLastSeenVisibilitiesAsync(IReadOnlyCollection<Guid> subjectUserIds, CancellationToken cancellationToken);

    Task<IReadOnlyList<Guid>> ListUserIdsByDiscoverabilityAsync(IReadOnlyCollection<ProfileDiscoverability> discoverabilities, CancellationToken cancellationToken);
}
