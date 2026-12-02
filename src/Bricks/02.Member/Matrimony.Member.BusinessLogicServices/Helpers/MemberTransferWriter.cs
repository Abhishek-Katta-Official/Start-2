using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Domain.Rules;
using Matrimony.Member.Domain.Values;
using Matrimony.Member.DTOs.Requests;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Member.BusinessLogicServices.Helpers;

public sealed class MemberTransferWriter(IMemberTenantRepository tenants, MemberBureauWriter bureau)
{
    public async Task<MemberTenant> TransferTenantAsync(MemberAccount member, Guid tenantMembershipId, TransferTenantRequest request, ChangeContext context, CancellationToken cancellationToken)
    {
        var membership = (await tenants.ListByMemberAsync(member.Id, cancellationToken)).FirstOrDefault(item => item.Id == tenantMembershipId && item.IsActive) ?? throw RecordErrors.TenantMembershipInactive();
        await CloseBranchesAsync(member.Id, membership.Id, context.Now, cancellationToken);
        membership.Leave(TenantMembershipStatus.Transferred, context.Now);
        var joined = await bureau.JoinAsync(member, new TenantJoin(request.DestinationTenantId, request.DestinationBranchId, membership.ExternalMemberReference, true, BranchAssignmentReason.Transfer), context, cancellationToken);
        member.RecordEvent(MemberEventTypes.MemberTenantTransferred, context, null, ("fromTenantId", membership.TenantId.ToString()), ("toTenantId", request.DestinationTenantId.ToString()), ("reason", ReasonText.Require(request.Reason)));
        return joined;
    }

    public async Task<MemberBranchHistory> TransferBranchAsync(MemberAccount member, TransferBranchRequest request, ChangeContext context, CancellationToken cancellationToken)
    {
        var membership = await RequirePrimaryAsync(member.Id, cancellationToken);
        var reason = ReasonText.Require(request.Reason);
        var current = (await tenants.ListBranchHistoryAsync(member.Id, cancellationToken)).FirstOrDefault(assignment => assignment.MemberTenantId == membership.Id && assignment.IsCurrent);
        var assignment = await bureau.AssignAsync(member, membership, request.BranchId, BranchAssignmentReason.Transfer, reason, context, cancellationToken);
        member.RecordEvent(MemberEventTypes.MemberBranchTransferred, context, null, ("fromBranchId", current?.BranchId.ToString()), ("toBranchId", request.BranchId.ToString()), ("reason", reason));
        return assignment;
    }

    public async Task<MemberTenant> RequirePrimaryAsync(Guid memberId, CancellationToken cancellationToken) =>
        (await tenants.ListByMemberAsync(memberId, cancellationToken)).FirstOrDefault(membership => membership.IsActive && membership.IsPrimary) ?? throw RecordErrors.TenantMembershipInactive();

    private async Task CloseBranchesAsync(Guid memberId, Guid membershipId, DateTimeOffset now, CancellationToken cancellationToken) =>
        (await tenants.ListBranchHistoryAsync(memberId, cancellationToken)).Where(assignment => assignment.MemberTenantId == membershipId && assignment.IsCurrent).ToList().ForEach(assignment => assignment.Unassign(now));
}
