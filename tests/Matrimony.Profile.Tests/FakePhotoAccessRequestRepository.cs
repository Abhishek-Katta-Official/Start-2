using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Repositories;

namespace Matrimony.Profile.Tests;

public sealed class FakePhotoAccessRequestRepository : IPhotoAccessRequestRepository
{
    public List<PhotoAccessRequest> Added { get; } = [];

    public PhotoAccessRequest? SavedByAnotherCaller { get; set; }

    public int FindLatestCalls { get; private set; }

    public PhotoAccessRequest Add(PhotoAccessRequest request)
    {
        Added.Add(request);
        return request;
    }

    public Task<PhotoAccessRequest?> FindAsync(Guid id, CancellationToken cancellationToken) => throw new NotSupportedException();

    public Task<PhotoAccessRequest?> FindLatestAsync(Guid ownerUserId, Guid requesterUserId, CancellationToken cancellationToken) =>
        Task.FromResult(FindLatestCalls++ == 0 ? null : SavedByAnotherCaller);

    public Task<int> CountRequestedSinceAsync(Guid requesterUserId, DateTimeOffset since, CancellationToken cancellationToken) => Task.FromResult(0);

    public Task<IReadOnlyList<PhotoAccessRequest>> ListAsync(Guid memberUserId, PhotoRequestDirection direction, PhotoAccessRequestStatus? status, int take, CancellationToken cancellationToken) => throw new NotSupportedException();

    public Task<IReadOnlyList<PhotoAccessRequest>> ListOpenBetweenAsync(Guid firstUserId, Guid secondUserId, CancellationToken cancellationToken) => throw new NotSupportedException();
}
