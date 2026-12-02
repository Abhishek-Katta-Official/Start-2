using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Domain.Values;

namespace Matrimony.Member.BusinessLogicServices.Helpers;

public sealed class MemberMergeRecordMover(IMemberTenantRepository tenants, IMemberTagRepository tags, IMemberRecordRepository records)
{
    public async Task<int> MoveTenantsAsync(Guid sourceId, Guid targetId, ChangeContext context, CancellationToken cancellationToken)
    {
        var targetTenants = (await tenants.ListByMemberAsync(targetId, cancellationToken)).Where(membership => membership.IsActive).ToList();
        var sourceTenants = (await tenants.ListByMemberAsync(sourceId, cancellationToken)).Where(membership => membership.IsActive).ToList();
        var movable = sourceTenants.Where(membership => targetTenants.All(existing => existing.TenantId != membership.TenantId)).ToList();
        CloseAndMove(sourceTenants, movable, targetId, targetTenants.Any(existing => existing.IsPrimary), context.Now);
        await MoveBranchHistoryAsync(sourceId, targetId, movable.Select(membership => membership.Id).ToHashSet(), context.Now, cancellationToken);
        return movable.Count;
    }

    public async Task<int> MoveTagsAsync(Guid sourceId, Guid targetId, ChangeContext context, CancellationToken cancellationToken)
    {
        var targetTags = (await tags.ListAssignmentsAsync(targetId, cancellationToken)).Where(assignment => assignment.IsActive).Select(assignment => assignment.MemberTagId).ToHashSet();
        var sourceTags = (await tags.ListAssignmentsAsync(sourceId, cancellationToken)).Where(assignment => assignment.IsActive).ToList();
        sourceTags.Where(assignment => targetTags.Contains(assignment.MemberTagId)).ToList().ForEach(assignment => assignment.Remove(context));
        sourceTags.Where(assignment => !targetTags.Contains(assignment.MemberTagId)).ToList().ForEach(assignment => assignment.MoveTo(targetId));
        return sourceTags.Count;
    }

    public async Task<int> MoveConsentsAsync(Guid sourceId, Guid targetId, CancellationToken cancellationToken)
    {
        var consents = await records.ListConsentsAsync(sourceId, cancellationToken);
        consents.ToList().ForEach(consent => consent.MoveTo(targetId));
        return consents.Count;
    }

    public async Task<int> MoveRelationshipsAsync(Guid sourceId, Guid targetId, CancellationToken cancellationToken)
    {
        var targetRelated = (await records.ListRelationshipsAsync(targetId, cancellationToken)).Where(relationship => relationship.IsOpen).Select(relationship => relationship.OtherMemberId(targetId)).ToHashSet();
        var sourceRelationships = (await records.ListRelationshipsAsync(sourceId, cancellationToken)).Where(relationship => relationship.IsOpen).ToList();
        var conflicting = sourceRelationships.Where(relationship => relationship.OtherMemberId(sourceId) == targetId || targetRelated.Contains(relationship.OtherMemberId(sourceId))).ToList();
        conflicting.ForEach(relationship => relationship.Decide(MemberRelationshipStatus.Ended));
        sourceRelationships.Except(conflicting).ToList().ForEach(relationship => relationship.Repoint(sourceId, targetId));
        return sourceRelationships.Count - conflicting.Count;
    }

    private async Task MoveBranchHistoryAsync(Guid sourceId, Guid targetId, IReadOnlySet<Guid> movedMembershipIds, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var history = await tenants.ListBranchHistoryAsync(sourceId, cancellationToken);
        history.Where(assignment => movedMembershipIds.Contains(assignment.MemberTenantId)).ToList().ForEach(assignment => assignment.MoveTo(targetId));
        history.Where(assignment => !movedMembershipIds.Contains(assignment.MemberTenantId) && assignment.IsCurrent).ToList().ForEach(assignment => assignment.Unassign(now));
    }

    private static void CloseAndMove(IReadOnlyList<MemberTenant> sourceTenants, IReadOnlyList<MemberTenant> movable, Guid targetId, bool targetHasPrimary, DateTimeOffset now)
    {
        sourceTenants.Except(movable).ToList().ForEach(membership => membership.Leave(TenantMembershipStatus.Closed, now));
        movable.ToList().ForEach(membership => membership.MoveTo(targetId));
        if (targetHasPrimary) movable.ToList().ForEach(membership => membership.MakeSecondary());
    }
}
