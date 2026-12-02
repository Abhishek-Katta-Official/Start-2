using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Repositories;
using Matrimony.Preferences.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Preferences.Infrastructure.Repositories;

public sealed class PreferenceVersionRepository(PreferencesDbContext context) : IPreferenceVersionRepository
{
    public PreferenceVersion Add(PreferenceVersion version) => context.PreferenceVersions.Add(version).Entity;

    public async Task<IReadOnlyList<PreferenceVersion>> ListAsync(Guid preferenceSetId, CancellationToken cancellationToken) =>
        await context.PreferenceVersions.AsNoTracking().Where(version => version.PreferenceSetId == preferenceSetId).OrderByDescending(version => version.VersionNumber).ToListAsync(cancellationToken);

    public Task<PreferenceVersion?> FindAsync(Guid preferenceSetId, int versionNumber, CancellationToken cancellationToken) =>
        context.PreferenceVersions.AsNoTracking().FirstOrDefaultAsync(version => version.PreferenceSetId == preferenceSetId && version.VersionNumber == versionNumber, cancellationToken);

    public Task<PreferenceVersion?> FindPublishedAsync(Guid preferenceSetId, CancellationToken cancellationToken) =>
        context.PreferenceVersions.FirstOrDefaultAsync(version => version.PreferenceSetId == preferenceSetId && version.Status == PreferenceVersionStatus.Published, cancellationToken);
}
