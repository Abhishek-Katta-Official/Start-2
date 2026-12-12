using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.PrivacySafety.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.PrivacySafety.Infrastructure.Repositories;

public sealed class PrivacyPreferenceRepository(PrivacySafetyDbContext context) : IPrivacyPreferenceRepository
{
    public const int LookupChunkSize = 500;

    public void Add(PrivacyPreference preference) => context.PrivacyPreferences.Add(preference);

    public Task<PrivacyPreference?> FindAsync(Guid subjectUserId, CancellationToken cancellationToken) =>
        context.PrivacyPreferences.FirstOrDefaultAsync(preference => preference.SubjectUserId == subjectUserId, cancellationToken);

    public async Task<IReadOnlyDictionary<Guid, AudienceVisibility>> ListLastSeenVisibilitiesAsync(IReadOnlyCollection<Guid> subjectUserIds, CancellationToken cancellationToken)
    {
        var visibilities = new Dictionary<Guid, AudienceVisibility>();
        foreach (var chunk in subjectUserIds.Distinct().Chunk(LookupChunkSize))
            foreach (var pair in await ListLastSeenChunkAsync(chunk, cancellationToken)) visibilities[pair.Key] = pair.Value;
        return visibilities;
    }

    public async Task<IReadOnlyList<Guid>> ListUserIdsByDiscoverabilityAsync(IReadOnlyCollection<ProfileDiscoverability> discoverabilities, CancellationToken cancellationToken) =>
        discoverabilities.Count == 0
            ? []
            : await context.PrivacyPreferences.AsNoTracking()
                .Where(preference => discoverabilities.Contains(preference.ProfileDiscoverability))
                .Select(preference => preference.SubjectUserId)
                .ToListAsync(cancellationToken);

    private Task<Dictionary<Guid, AudienceVisibility>> ListLastSeenChunkAsync(Guid[] subjectUserIds, CancellationToken cancellationToken) =>
        context.PrivacyPreferences.AsNoTracking()
            .Where(preference => subjectUserIds.Contains(preference.SubjectUserId))
            .Select(preference => new { preference.SubjectUserId, preference.LastSeenVisibility })
            .ToDictionaryAsync(preference => preference.SubjectUserId, preference => preference.LastSeenVisibility, cancellationToken);
}
