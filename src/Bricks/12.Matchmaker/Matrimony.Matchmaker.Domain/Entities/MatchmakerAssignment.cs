using Matrimony.Matchmaker.Domain.Enums;
using Matrimony.Matchmaker.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Matchmaker.Domain.Entities;

public sealed class MatchmakerAssignment : AuditableEntity
{
    private MatchmakerAssignment()
    {
    }

    public Guid MemberUserId { get; private set; }

    public Guid MatchmakerId { get; private set; }

    public Guid MatchmakerUserId { get; private set; }

    public Guid TenantId { get; private set; }

    public Guid BranchId { get; private set; }

    public MatchmakerAssignmentStatus Status { get; private set; }

    public string Reason { get; private set; } = string.Empty;

    public DateTimeOffset AssignedOn { get; private set; }

    public Guid? AssignedByUserId { get; private set; }

    public DateTimeOffset? EndedOn { get; private set; }

    public Guid? EndedByUserId { get; private set; }

    public string? EndReason { get; private set; }

    public DateTimeOffset? ChangeRequestedOn { get; private set; }

    public string? ChangeRequestReason { get; private set; }

    public DateTimeOffset? LastServedOn { get; private set; }

    public bool IsActive => Status == MatchmakerAssignmentStatus.Active;

    public static MatchmakerAssignment Begin(MatchmakerStaff matchmaker, AssignmentStart start) => new()
    {
        MemberUserId = start.MemberUserId,
        MatchmakerId = matchmaker.Id,
        MatchmakerUserId = matchmaker.UserId,
        TenantId = matchmaker.TenantId,
        BranchId = matchmaker.BranchId,
        Status = MatchmakerAssignmentStatus.Active,
        Reason = start.Reason,
        AssignedOn = start.Now,
        AssignedByUserId = start.ActorUserId
    };

    public void End(AssignmentEnding ending) =>
        (Status, EndedOn, EndedByUserId, EndReason) = (MatchmakerAssignmentStatus.Ended, ending.Now, ending.ActorUserId, ending.Reason);

    public void AskForChange(string reason, DateTimeOffset now) => (ChangeRequestedOn, ChangeRequestReason) = (now, reason);

    public void MarkServed(DateTimeOffset now) => LastServedOn = now;
}
