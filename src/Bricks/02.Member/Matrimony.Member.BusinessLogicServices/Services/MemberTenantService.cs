using Matrimony.Member.BusinessLogicServices.Helpers;
using Matrimony.Member.BusinessLogicServices.Interfaces;
using Matrimony.Member.BusinessLogicServices.Mappers;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Domain.Rules;
using Matrimony.Member.Domain.Values;
using Matrimony.Member.DTOs.Requests;
using Matrimony.Member.DTOs.Responses;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Member.BusinessLogicServices.Services;

public sealed class MemberTenantService(
    IMemberTenantRepository tenants,
    MemberAccessGuard guard,
    TenantScopeGuard tenantScope,
    MemberBureauWriter bureau,
    MemberTransferWriter transfers,
    MemberChangeCommitter committer,
    MemberClock clock) : IMemberTenantService
{
    public async Task<IReadOnlyList<MemberTenantResponse>> ListTenantsAsync(Guid actorUserId, Guid memberId, CancellationToken cancellationToken)
    {
        var guarded = await guard.RequireAsync(actorUserId, memberId, MemberOperation.ViewTenants, cancellationToken);
        return (await tenants.ListByMemberAsync(guarded.Member.Id, cancellationToken)).MapToResponses();
    }

    public async Task<IReadOnlyList<MemberTenantResponse>> AssociateAsync(Guid actorUserId, Guid memberId, AssociateTenantRequest request, CancellationToken cancellationToken)
    {
        var guarded = await guard.RequireAsync(actorUserId, memberId, MemberOperation.TransferTenant, cancellationToken);
        await tenantScope.EnsureTenantAsync(actorUserId, request.TenantId, cancellationToken);
        await bureau.JoinAsync(guarded.Member, new TenantJoin(request.TenantId, request.BranchId, request.ExternalMemberReference.TrimToNull(), request.IsPrimary, BranchAssignmentReason.Initial), clock.For(actorUserId), cancellationToken);
        await committer.CommitAsync(cancellationToken);
        return (await tenants.ListByMemberAsync(memberId, cancellationToken)).MapToResponses();
    }

    public async Task<IReadOnlyList<MemberTenantResponse>> TransferTenantAsync(Guid actorUserId, Guid memberId, Guid tenantMembershipId, TransferTenantRequest request, CancellationToken cancellationToken)
    {
        var guarded = await guard.RequireAsync(actorUserId, memberId, MemberOperation.TransferTenant, cancellationToken);
        await tenantScope.EnsureTenantAsync(actorUserId, request.DestinationTenantId, cancellationToken);
        await transfers.TransferTenantAsync(guarded.Member, tenantMembershipId, request, clock.For(actorUserId), cancellationToken);
        await committer.CommitAsync(cancellationToken);
        return (await tenants.ListByMemberAsync(memberId, cancellationToken)).MapToResponses();
    }

    public async Task<IReadOnlyList<MemberBranchHistoryResponse>> ListBranchHistoryAsync(Guid actorUserId, Guid memberId, CancellationToken cancellationToken)
    {
        var guarded = await guard.RequireAsync(actorUserId, memberId, MemberOperation.ViewTenants, cancellationToken);
        return (await tenants.ListBranchHistoryAsync(guarded.Member.Id, cancellationToken)).MapToResponses();
    }

    public async Task<IReadOnlyList<MemberBranchHistoryResponse>> AssignBranchAsync(Guid actorUserId, Guid memberId, AssignBranchRequest request, CancellationToken cancellationToken)
    {
        var guarded = await guard.RequireAsync(actorUserId, memberId, MemberOperation.AssignBranch, cancellationToken);
        await tenantScope.EnsureBranchAsync(actorUserId, request.BranchId, cancellationToken);
        BranchMoveRules.EnsureFirstPlacement(guarded.Member.BranchId, request.BranchId);
        await transfers.ReassignBranchAsync(guarded.Member, request, clock.For(actorUserId), cancellationToken);
        await committer.CommitAsync(cancellationToken);
        return (await tenants.ListBranchHistoryAsync(memberId, cancellationToken)).MapToResponses();
    }

    public async Task<IReadOnlyList<MemberBranchHistoryResponse>> TransferBranchAsync(Guid actorUserId, Guid memberId, TransferBranchRequest request, CancellationToken cancellationToken)
    {
        var guarded = await guard.RequireAsync(actorUserId, memberId, MemberOperation.TransferBranch, cancellationToken);
        await tenantScope.EnsureBranchAsync(actorUserId, request.BranchId, cancellationToken);
        BranchMoveRules.EnsureFirstPlacement(guarded.Member.BranchId, request.BranchId);
        await transfers.TransferBranchAsync(guarded.Member, request, clock.For(actorUserId), cancellationToken);
        await committer.CommitAsync(cancellationToken);
        return (await tenants.ListBranchHistoryAsync(memberId, cancellationToken)).MapToResponses();
    }
}
