using System.Text.Json;
using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Domain.Rules;
using Matrimony.Member.Domain.Values;

namespace Matrimony.Member.BusinessLogicServices.Helpers;

public sealed class MemberMergeExecutor(MemberMergeLinkMover linkMover, MemberMergeRecordMover recordMover, IMemberStatusHistoryRepository history, IMemberRecordRepository records)
{
    public async Task<MemberMergeHistory> MergeAsync(MemberAccount source, MemberAccount target, string reason, ChangeContext context, CancellationToken cancellationToken)
    {
        EnsureMergeable(source, target, reason);
        var plan = await MoveRecordsAsync(source.Id, target.Id, context, cancellationToken);
        history.Add(source.MarkMerged(target.Id, new StatusReason("MERGED", reason), context));
        target.ServeFromBranch(target.BranchId ?? source.BranchId);
        return records.Add(MemberMergeHistory.Record(source.Id, target.Id, reason.Trim(), JsonSerializer.Serialize(plan), context));
    }

    private async Task<Dictionary<string, int>> MoveRecordsAsync(Guid sourceId, Guid targetId, ChangeContext context, CancellationToken cancellationToken) => new()
    {
        ["linkedUsers"] = await linkMover.MoveLinksAsync(sourceId, targetId, context, cancellationToken),
        ["accessGrants"] = await linkMover.MoveGrantsAsync(sourceId, targetId, context.Now, cancellationToken),
        ["tenantAssociations"] = await recordMover.MoveTenantsAsync(sourceId, targetId, context, cancellationToken),
        ["tags"] = await recordMover.MoveTagsAsync(sourceId, targetId, context, cancellationToken),
        ["consents"] = await recordMover.MoveConsentsAsync(sourceId, targetId, cancellationToken),
        ["relationships"] = await recordMover.MoveRelationshipsAsync(sourceId, targetId, cancellationToken),
    };

    private static void EnsureMergeable(MemberAccount source, MemberAccount target, string reason)
    {
        if (source.Id == target.Id) throw RecordErrors.SameMerge();
        if (string.IsNullOrWhiteSpace(reason)) throw MemberErrors.ReasonRequired();
        if (!MemberLifecycle.CanMerge(source.Status) || target.IsTerminal) throw RecordErrors.MergeNotAllowed();
    }
}
