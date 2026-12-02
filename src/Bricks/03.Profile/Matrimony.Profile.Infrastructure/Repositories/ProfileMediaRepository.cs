using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Profile.Infrastructure.Repositories;

public sealed class ProfileMediaRepository(ProfileDbContext context) : IProfileMediaRepository
{
    public ProfileMedia Add(ProfileMedia media) => context.ProfileMedia.Add(media).Entity;

    public void Remove(ProfileMedia media) => context.ProfileMedia.Remove(media);

    public Task<ProfileMedia?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.ProfileMedia.FirstOrDefaultAsync(media => media.Id == id, cancellationToken);

    public async Task<IReadOnlyList<ProfileMedia>> ListByProfileAsync(Guid profileId, CancellationToken cancellationToken) =>
        await context.ProfileMedia.Where(media => media.ProfileId == profileId).OrderBy(media => media.DisplayOrder).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ProfileMedia>> ListByProfilesAsync(IReadOnlyCollection<Guid> profileIds, CancellationToken cancellationToken) =>
        await context.ProfileMedia.AsNoTracking().Where(media => profileIds.Contains(media.ProfileId)).OrderBy(media => media.DisplayOrder).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ProfileMedia>> ListPendingAsync(CancellationToken cancellationToken) =>
        await context.ProfileMedia.AsNoTracking().Where(media => media.ApprovalStatus == ApprovalStatus.Pending).OrderBy(media => media.UploadedOn).ToListAsync(cancellationToken);
}
