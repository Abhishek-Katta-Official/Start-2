using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;

namespace Matrimony.Profile.Domain.Repositories;

public interface IPhotoAccessRequestRepository
{
    PhotoAccessRequest Add(PhotoAccessRequest request);

    Task<PhotoAccessRequest?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<PhotoAccessRequest?> FindLatestAsync(Guid ownerUserId, Guid requesterUserId, CancellationToken cancellationToken);

    Task<int> CountRequestedSinceAsync(Guid requesterUserId, DateTimeOffset since, CancellationToken cancellationToken);

    Task<IReadOnlyList<PhotoAccessRequest>> ListAsync(Guid memberUserId, PhotoRequestDirection direction, PhotoAccessRequestStatus? status, int take, CancellationToken cancellationToken);

    Task<IReadOnlyList<PhotoAccessRequest>> ListOpenBetweenAsync(Guid firstUserId, Guid secondUserId, CancellationToken cancellationToken);
}
