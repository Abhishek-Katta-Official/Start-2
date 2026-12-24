using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Domain.Rules;
using Matrimony.Member.Domain.Values;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Directory;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Member.BusinessLogicServices.Helpers;

public sealed class MemberBureauSync(IMemberTenantRepository tenants, IBranchDirectory branches, MemberBureauWriter bureau)
{
    public async Task SyncAsync(MemberAccount member, Guid branchId, ChangeContext context, CancellationToken cancellationToken)
    {
        var tenantId = await branches.FindTenantOfActiveBranchAsync(branchId, cancellationToken) ?? throw MemberErrors.TenantUnavailable();
        var active = (await tenants.ListByMemberAsync(member.Id, cancellationToken)).Where(membership => membership.IsActive).ToList();
        var current = active.FirstOrDefault(membership => membership.TenantId == tenantId);
        if (current is null && active.Any(membership => membership.IsPrimary)) throw new BusinessRuleException("member.other_bureau", "You already belong to another bureau. Ask the bureau to transfer your membership.");
        await (current is null
            ? bureau.JoinAsync(member, new TenantJoin(tenantId, branchId, null, true, BranchAssignmentReason.Initial), context, cancellationToken)
            : ReassignAsync(member, current, branchId, context, cancellationToken));
    }

    private async Task<MemberTenant> ReassignAsync(MemberAccount member, MemberTenant membership, Guid branchId, ChangeContext context, CancellationToken cancellationToken)
    {
        var current = (await tenants.ListBranchHistoryAsync(member.Id, cancellationToken)).FirstOrDefault(assignment => assignment.MemberTenantId == membership.Id && assignment.IsCurrent);
        if (current?.BranchId != branchId) await ChangeAsync(member, membership, new BranchChoice(current?.BranchId, branchId), context, cancellationToken);
        return membership;
    }

    private async Task ChangeAsync(MemberAccount member, MemberTenant membership, BranchChoice choice, ChangeContext context, CancellationToken cancellationToken)
    {
        await bureau.AssignAsync(member, membership, choice.ToBranchId, choice.Reason, "Chosen by the member", context, cancellationToken);
        if (choice.FromBranchId is { } left) member.RecordEvent(MemberEventTypes.MemberBranchTransferred, context, null, ("fromBranchId", left.ToString()), ("toBranchId", choice.ToBranchId.ToString()));
    }
}
