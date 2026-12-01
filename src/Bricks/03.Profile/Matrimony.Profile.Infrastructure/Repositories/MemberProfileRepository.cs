using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Queries;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.Infrastructure.Persistence;
using Matrimony.Profile.Infrastructure.Repositories.Querying;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Profile.Infrastructure.Repositories;

public sealed class MemberProfileRepository(ProfileDbContext context) : IMemberProfileRepository
{
    public MemberProfile Add(MemberProfile entity) => context.MemberProfiles.Add(entity).Entity;

    public Task<MemberProfile?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.MemberProfiles.FirstOrDefaultAsync(profile => profile.Id == id, cancellationToken);

    public Task<MemberProfile?> FindByOwnerAsync(Guid ownerUserId, CancellationToken cancellationToken) =>
        context.MemberProfiles.FirstOrDefaultAsync(profile => profile.OwnerUserId == ownerUserId, cancellationToken);

    public async Task<IReadOnlyList<MemberProfile>> ListAsync(CancellationToken cancellationToken) =>
        await context.MemberProfiles.AsNoTracking().OrderBy(profile => profile.CreatedOn).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<MemberProfile>> ListByStatusAsync(MemberProfileStatus status, CancellationToken cancellationToken) =>
        await context.MemberProfiles.AsNoTracking().Where(profile => profile.Status == status).OrderBy(profile => profile.SubmittedOn).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<MemberProfile>> SearchAsync(ProfileSearchCriteria criteria, CancellationToken cancellationToken) =>
        await context.MemberProfiles.AsNoTracking().ApplyCriteria(criteria).OrderByDescending(profile => profile.ReviewedOn).Take(criteria.Limit).ToListAsync(cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);
}
