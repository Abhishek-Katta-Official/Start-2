using Matrimony.Profile.Domain.Entities;

namespace Matrimony.Profile.Domain.Repositories;

public interface IProfileVersionRepository
{
    ProfileVersion Add(ProfileVersion version);

    Task<IReadOnlyList<ProfileVersion>> ListAsync(Guid profileId, CancellationToken cancellationToken);

    Task<ProfileVersion?> FindAsync(Guid profileId, int versionNumber, CancellationToken cancellationToken);
}
