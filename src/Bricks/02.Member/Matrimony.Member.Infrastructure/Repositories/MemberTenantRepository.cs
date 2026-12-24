using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Member.Infrastructure.Repositories;

public sealed class MemberTenantRepository(MemberDbContext context) : IMemberTenantRepository
{
    public MemberTenant Add(MemberTenant entity) => context.MemberTenants.Add(entity).Entity;

    public MemberBranchHistory Add(MemberBranchHistory entity) => context.MemberBranchHistory.Add(entity).Entity;

    public async Task<IReadOnlyList<MemberTenant>> ListByMemberAsync(Guid memberId, CancellationToken cancellationToken) =>
        await context.MemberTenants.Where(membership => membership.MemberId == memberId).OrderByDescending(membership => membership.JoinedOn).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<MemberTenant>> ListByMemberInAnyTenantAsync(Guid memberId, CancellationToken cancellationToken) =>
        await context.MemberTenants.IgnoreQueryFilters().Where(membership => !membership.IsDeleted && membership.MemberId == memberId).OrderByDescending(membership => membership.JoinedOn).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<MemberTenant>> ListActiveByMembersAsync(IReadOnlyCollection<Guid> memberIds, CancellationToken cancellationToken) =>
        await context.MemberTenants.AsNoTracking().Where(membership => memberIds.Contains(membership.MemberId) && membership.MembershipStatus == TenantMembershipStatus.Active).ToListAsync(cancellationToken);

    public Task<bool> IsExternalReferenceTakenAsync(Guid tenantId, string externalReference, Guid? exceptMemberId, CancellationToken cancellationToken) =>
        context.MemberTenants.AnyAsync(membership => membership.TenantId == tenantId && membership.ExternalMemberReference == externalReference
            && membership.MembershipStatus == TenantMembershipStatus.Active && membership.MemberId != exceptMemberId, cancellationToken);

    public async Task<IReadOnlyList<MemberBranchHistory>> ListBranchHistoryAsync(Guid memberId, CancellationToken cancellationToken) =>
        await context.MemberBranchHistory.Where(assignment => assignment.MemberId == memberId).OrderByDescending(assignment => assignment.AssignedOn).ToListAsync(cancellationToken);
}
