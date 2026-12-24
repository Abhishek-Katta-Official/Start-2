using Matrimony.Matchmaker.Domain.Rules;
using Matrimony.Matchmaker.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Matchmaker.Domain.Entities;

public sealed class MatchmakerActivity : AuditableEntity
{
    private MatchmakerActivity()
    {
    }

    public Guid TenantId { get; private set; }

    public Guid BranchId { get; private set; }

    public Guid MatchmakerId { get; private set; }

    public Guid? AssignmentId { get; private set; }

    public Guid? MemberUserId { get; private set; }

    public string Action { get; private set; } = string.Empty;

    public Guid? ActorUserId { get; private set; }

    public Guid? TargetUserId { get; private set; }

    public Guid? SourceEventId { get; private set; }

    public string? Detail { get; private set; }

    public DateTimeOffset OccurredOn { get; private set; }

    public static MatchmakerActivity Record(MatchmakerAssignment assignment, ActivityDraft draft) => new()
    {
        TenantId = assignment.TenantId,
        BranchId = assignment.BranchId,
        MatchmakerId = assignment.MatchmakerId,
        AssignmentId = assignment.Id,
        MemberUserId = assignment.MemberUserId,
        Action = draft.Action,
        ActorUserId = draft.ActorUserId,
        TargetUserId = draft.TargetUserId,
        SourceEventId = draft.SourceEventId,
        OccurredOn = draft.OccurredOn
    };

    public static MatchmakerActivity RecordCapacity(MatchmakerStaff matchmaker, int earlierLimit, Guid actorUserId, DateTimeOffset now) => new()
    {
        TenantId = matchmaker.TenantId,
        BranchId = matchmaker.BranchId,
        MatchmakerId = matchmaker.Id,
        Action = MatchmakerActivityActions.CapacityChanged,
        ActorUserId = actorUserId,
        Detail = $"{earlierLimit} to {matchmaker.CapacityLimit}",
        OccurredOn = now
    };
}
