using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Domain.Rules;
using Matrimony.Member.Domain.Values;
using Matrimony.SharedKernel.Directory;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Member.BusinessLogicServices.Helpers;

public sealed class MemberBureauWriter(IMemberTenantRepository tenants, IBranchDirectory branches)
{
    public async Task<MemberTenant> JoinAsync(MemberAccount member, TenantJoin join, ChangeContext context, CancellationToken cancellationToken)
    {
        await EnsureJoinAllowedAsync(member.Id, join, cancellationToken);
        var membership = tenants.Add(MemberTenant.Join(member.Id, join.TenantId, join.IsPrimary, join.ExternalReference, context));
        member.RecordEvent(MemberEventTypes.MemberTenantAssociated, context, null, ("tenantId", join.TenantId.ToString()), ("isPrimary", join.IsPrimary.ToString()));
        if (join.BranchId is { } branchId) await AssignAsync(member, membership, branchId, join.Reason, null, context, cancellationToken);
        return membership;
    }

    public async Task<MemberBranchHistory> AssignAsync(MemberAccount member, MemberTenant membership, Guid branchId, BranchAssignmentReason reason, string? remarks, ChangeContext context, CancellationToken cancellationToken)
    {
        await EnsureBranchInTenantAsync(branchId, membership.TenantId, cancellationToken);
        var current = (await tenants.ListBranchHistoryAsync(member.Id, cancellationToken)).Where(assignment => assignment.MemberTenantId == membership.Id && assignment.IsCurrent).ToList();
        CloseCurrent(current, branchId, context.Now);
        if (membership.IsPrimary) member.ServeFromBranch(branchId);
        return tenants.Add(MemberBranchHistory.Assign(membership, branchId, reason, remarks, context));
    }

    public async Task LeaveBranchAsync(MemberAccount member, ChangeContext context, CancellationToken cancellationToken)
    {
        var current = (await tenants.ListBranchHistoryAsync(member.Id, cancellationToken)).Where(assignment => assignment.IsCurrent).ToList();
        if (current.Count == 0) return;
        foreach (var assignment in current) assignment.Unassign(context.Now);
        member.RecordEvent(MemberEventTypes.MemberBranchTransferred, context, null, ("fromBranchId", current[0].BranchId.ToString()), ("toBranchId", null));
    }

    public async Task EnsureBranchInTenantAsync(Guid branchId, Guid tenantId, CancellationToken cancellationToken)
    {
        if (await branches.FindTenantOfActiveBranchAsync(branchId, cancellationToken) != tenantId) throw MemberErrors.BranchOutsideTenant();
    }

    private async Task EnsureJoinAllowedAsync(Guid memberId, TenantJoin join, CancellationToken cancellationToken)
    {
        var active = (await tenants.ListByMemberAsync(memberId, cancellationToken)).Where(membership => membership.IsActive).ToList();
        if (active.Any(membership => membership.TenantId == join.TenantId)) throw RecordErrors.SameTenant();
        if (join.IsPrimary && active.Any(membership => membership.IsPrimary)) throw RecordErrors.PrimaryTenantExists();
        await EnsureReferenceFreeAsync(memberId, join, cancellationToken);
    }

    private async Task EnsureReferenceFreeAsync(Guid memberId, TenantJoin join, CancellationToken cancellationToken)
    {
        if (join.ExternalReference is { } reference && await tenants.IsExternalReferenceTakenAsync(join.TenantId, reference, memberId, cancellationToken)) throw RecordErrors.ExternalReferenceTaken();
    }

    private static void CloseCurrent(IReadOnlyList<MemberBranchHistory> current, Guid branchId, DateTimeOffset now)
    {
        if (current.Any(assignment => assignment.BranchId == branchId)) throw RecordErrors.SameBranch();
        foreach (var assignment in current) assignment.Unassign(now);
    }
}
