using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Profile.Infrastructure.Repositories;

public sealed class ProfileVersionRepository(ProfileDbContext context) : IProfileVersionRepository
{
    public ProfileVersion Add(ProfileVersion version) => context.ProfileVersions.Add(version).Entity;

    public async Task<IReadOnlyList<ProfileVersion>> ListAsync(Guid profileId, CancellationToken cancellationToken) =>
        await context.ProfileVersions.AsNoTracking().Where(version => version.ProfileId == profileId).OrderByDescending(version => version.VersionNumber).ToListAsync(cancellationToken);

    public Task<ProfileVersion?> FindAsync(Guid profileId, int versionNumber, CancellationToken cancellationToken) =>
        context.ProfileVersions.AsNoTracking().FirstOrDefaultAsync(version => version.ProfileId == profileId && version.VersionNumber == versionNumber, cancellationToken);
}
