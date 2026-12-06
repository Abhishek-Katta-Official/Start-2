using Matrimony.Tenant.Domain.Entities;
using Matrimony.Tenant.Domain.Repositories;
using Matrimony.Tenant.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Tenant.Infrastructure.Repositories;

public sealed class TenantMembershipRepository(TenantDbContext context) : ITenantMembershipRepository
{
    public void Add(TenantInvitation invitation) => context.TenantInvitations.Add(invitation);

    public void Add(TenantUser user) => context.TenantUsers.Add(user);

    public async Task<IReadOnlyList<TenantInvitation>> ListInvitationsAsync(Guid tenantId, CancellationToken cancellationToken) =>
        await context.TenantInvitations.Where(invitation => invitation.TenantId == tenantId).OrderByDescending(invitation => invitation.LastSentOn).ToListAsync(cancellationToken);

    public Task<TenantInvitation?> FindInvitationByTokenHashAcrossTenantsAsync(string tokenHash, CancellationToken cancellationToken) =>
        context.TenantInvitations.IgnoreQueryFilters().FirstOrDefaultAsync(invitation => invitation.TokenHash == tokenHash && !invitation.IsDeleted, cancellationToken);

    public async Task<IReadOnlyList<TenantUser>> ListUsersAsync(Guid tenantId, CancellationToken cancellationToken) =>
        await context.TenantUsers.AsNoTracking().Where(user => user.TenantId == tenantId).OrderBy(user => user.JoinedOn).ToListAsync(cancellationToken);
}
