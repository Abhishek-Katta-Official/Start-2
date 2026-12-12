using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.PrivacySafety.Domain.Repositories;

namespace Matrimony.PrivacySafety.Tests.Fakes;

public sealed class FakePrivacyPreferenceRepository : IPrivacyPreferenceRepository
{
    public List<PrivacyPreference> Stored { get; } = [];

    public void Add(PrivacyPreference preference) => Stored.Add(preference);

    public Task<PrivacyPreference?> FindAsync(Guid subjectUserId, CancellationToken cancellationToken) =>
        Task.FromResult(Stored.FirstOrDefault(preference => preference.SubjectUserId == subjectUserId));

    public Task<IReadOnlyDictionary<Guid, AudienceVisibility>> ListLastSeenVisibilitiesAsync(IReadOnlyCollection<Guid> subjectUserIds, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyDictionary<Guid, AudienceVisibility>>(Stored.Where(preference => subjectUserIds.Contains(preference.SubjectUserId)).ToDictionary(preference => preference.SubjectUserId, preference => preference.LastSeenVisibility));

    public Task<IReadOnlyList<Guid>> ListUserIdsByDiscoverabilityAsync(IReadOnlyCollection<ProfileDiscoverability> discoverabilities, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<Guid>>(Stored.Where(preference => discoverabilities.Contains(preference.ProfileDiscoverability)).Select(preference => preference.SubjectUserId).ToList());
}
