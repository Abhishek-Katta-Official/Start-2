using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Profile.Infrastructure.Repositories;

public sealed class PhotoAccessRequestRepository(ProfileDbContext context) : IPhotoAccessRequestRepository
{
    public PhotoAccessRequest Add(PhotoAccessRequest request) => context.PhotoAccessRequests.Add(request).Entity;

    public Task<PhotoAccessRequest?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.PhotoAccessRequests.FirstOrDefaultAsync(request => request.Id == id, cancellationToken);

    public Task<PhotoAccessRequest?> FindLatestAsync(Guid ownerUserId, Guid requesterUserId, CancellationToken cancellationToken) =>
        context.PhotoAccessRequests
            .Where(request => request.OwnerUserId == ownerUserId && request.RequesterUserId == requesterUserId)
            .OrderByDescending(request => (request.Status == PhotoAccessRequestStatus.Pending || request.Status == PhotoAccessRequestStatus.Approved))
            .ThenByDescending(request => request.RequestedOn)
            .FirstOrDefaultAsync(cancellationToken);

    public Task<int> CountRequestedSinceAsync(Guid requesterUserId, DateTimeOffset since, CancellationToken cancellationToken) =>
        context.PhotoAccessRequests.CountAsync(request => request.RequesterUserId == requesterUserId && request.RequestedOn >= since, cancellationToken);

    public async Task<IReadOnlyList<PhotoAccessRequest>> ListAsync(Guid memberUserId, PhotoRequestDirection direction, PhotoAccessRequestStatus? status, int take, CancellationToken cancellationToken) =>
        await context.PhotoAccessRequests.AsNoTracking()
            .Where(request => direction == PhotoRequestDirection.Incoming ? request.OwnerUserId == memberUserId : request.RequesterUserId == memberUserId)
            .Where(request => status == null || request.Status == status)
            .OrderByDescending(request => request.RequestedOn)
            .Take(take)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<PhotoAccessRequest>> ListOpenBetweenAsync(Guid firstUserId, Guid secondUserId, CancellationToken cancellationToken) =>
        await context.PhotoAccessRequests
            .Where(request => (request.OwnerUserId == firstUserId && request.RequesterUserId == secondUserId) || (request.OwnerUserId == secondUserId && request.RequesterUserId == firstUserId))
            .Where(request => (request.Status == PhotoAccessRequestStatus.Pending || request.Status == PhotoAccessRequestStatus.Approved))
            .ToListAsync(cancellationToken);
}
