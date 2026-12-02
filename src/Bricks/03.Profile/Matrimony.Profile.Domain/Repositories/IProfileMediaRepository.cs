using Matrimony.Profile.Domain.Entities;

namespace Matrimony.Profile.Domain.Repositories;

public interface IProfileMediaRepository
{
    ProfileMedia Add(ProfileMedia media);

    void Remove(ProfileMedia media);

    Task<ProfileMedia?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<ProfileMedia>> ListByProfileAsync(Guid profileId, CancellationToken cancellationToken);

    Task<IReadOnlyList<ProfileMedia>> ListByProfilesAsync(IReadOnlyCollection<Guid> profileIds, CancellationToken cancellationToken);

    Task<IReadOnlyList<ProfileMedia>> ListPendingAsync(CancellationToken cancellationToken);
}
