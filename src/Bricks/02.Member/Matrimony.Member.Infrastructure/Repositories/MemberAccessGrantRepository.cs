using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Member.Infrastructure.Repositories;

public sealed class MemberAccessGrantRepository(MemberDbContext context) : IMemberAccessGrantRepository
{
    public MemberAccessGrant Add(MemberAccessGrant entity) => context.MemberAccessGrants.Add(entity).Entity;

    public Task<MemberAccessGrant?> FindAsync(Guid memberId, Guid grantId, CancellationToken cancellationToken) =>
        context.MemberAccessGrants.FirstOrDefaultAsync(grant => grant.MemberId == memberId && grant.Id == grantId, cancellationToken);

    public async Task<IReadOnlyList<MemberAccessGrant>> ListByMemberAsync(Guid memberId, CancellationToken cancellationToken) =>
        await context.MemberAccessGrants.Where(grant => grant.MemberId == memberId).OrderByDescending(grant => grant.GrantedOn).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<MemberAccessGrant>> ListByUserAsync(Guid identityUserId, CancellationToken cancellationToken) =>
        await context.MemberAccessGrants.Where(grant => grant.IdentityUserId == identityUserId && grant.RevokedOn == null).ToListAsync(cancellationToken);
}
