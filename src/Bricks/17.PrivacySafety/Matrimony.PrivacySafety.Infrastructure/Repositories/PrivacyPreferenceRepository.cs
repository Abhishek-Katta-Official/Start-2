using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.PrivacySafety.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.PrivacySafety.Infrastructure.Repositories;

public sealed class PrivacyPreferenceRepository(PrivacySafetyDbContext context) : IPrivacyPreferenceRepository
{
    public void Add(PrivacyPreference preference) => context.PrivacyPreferences.Add(preference);

    public Task<PrivacyPreference?> FindAsync(Guid subjectUserId, CancellationToken cancellationToken) =>
        context.PrivacyPreferences.FirstOrDefaultAsync(preference => preference.SubjectUserId == subjectUserId, cancellationToken);

    public async Task<IReadOnlyList<Guid>> ListUserIdsByDiscoverabilityAsync(IReadOnlyCollection<ProfileDiscoverability> discoverabilities, CancellationToken cancellationToken) =>
        discoverabilities.Count == 0
            ? []
            : await context.PrivacyPreferences.AsNoTracking()
                .Where(preference => discoverabilities.Contains(preference.ProfileDiscoverability))
                .Select(preference => preference.SubjectUserId)
                .ToListAsync(cancellationToken);
}
