using Matrimony.Member.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Member.Domain.Entities;

public sealed class MemberMergeHistory : AuditableEntity
{
    private MemberMergeHistory()
    {
    }

    public Guid SourceMemberId { get; private set; }

    public Guid TargetMemberId { get; private set; }

    public string MergeReason { get; private set; } = string.Empty;

    public DateTimeOffset MergedOn { get; private set; }

    public Guid MergedByUserId { get; private set; }

    public string? MergeReference { get; private set; }

    public string? ReversalReference { get; private set; }

    public string MergePlan { get; private set; } = string.Empty;

    public static MemberMergeHistory Record(Guid sourceMemberId, Guid targetMemberId, string reason, string mergePlan, ChangeContext context) => new()
    {
        SourceMemberId = sourceMemberId,
        TargetMemberId = targetMemberId,
        MergeReason = reason,
        MergedOn = context.Now,
        MergedByUserId = context.ActorUserId ?? Guid.Empty,
        MergeReference = $"MRG-{context.Now:yyyyMMddHHmmss}",
        MergePlan = mergePlan
    };
}
