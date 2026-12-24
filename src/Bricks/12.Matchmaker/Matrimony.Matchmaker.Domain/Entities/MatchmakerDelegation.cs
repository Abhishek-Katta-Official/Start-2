using Matrimony.Matchmaker.Domain.Enums;
using Matrimony.Matchmaker.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Matchmaker.Domain.Entities;

public sealed class MatchmakerDelegation : AuditableEntity
{
    private const char Separator = ',';

    private MatchmakerDelegation()
    {
    }

    public Guid AssignmentId { get; private set; }

    public Guid MemberUserId { get; private set; }

    public Guid MatchmakerUserId { get; private set; }

    public Guid TenantId { get; private set; }

    public Guid BranchId { get; private set; }

    public string Actions { get; private set; } = string.Empty;

    public DelegationMethod Method { get; private set; }

    public string? Note { get; private set; }

    public Guid GrantedByUserId { get; private set; }

    public DateTimeOffset GrantedOn { get; private set; }

    public DateTimeOffset ExpiresOn { get; private set; }

    public MatchmakerDelegationStatus Status { get; private set; }

    public DateTimeOffset? EndedOn { get; private set; }

    public Guid? EndedByUserId { get; private set; }

    public bool IsWithdrawnByMember { get; private set; }

    public static MatchmakerDelegation Grant(MatchmakerAssignment assignment, DelegationGrant grant, DateTimeOffset now) => new()
    {
        AssignmentId = assignment.Id,
        MemberUserId = assignment.MemberUserId,
        MatchmakerUserId = assignment.MatchmakerUserId,
        TenantId = assignment.TenantId,
        BranchId = assignment.BranchId,
        Actions = string.Join(Separator, grant.Actions),
        Method = grant.Method,
        Note = grant.Note,
        GrantedByUserId = grant.GrantedByUserId,
        GrantedOn = now,
        ExpiresOn = now.AddDays(grant.Days),
        Status = MatchmakerDelegationStatus.Active
    };

    public IReadOnlyList<string> ListActions() => Actions.Split(Separator, StringSplitOptions.RemoveEmptyEntries);

    public bool IsEffective(DateTimeOffset now) => Status == MatchmakerDelegationStatus.Active && ExpiresOn > now;

    public bool Allows(string action, DateTimeOffset now) => IsEffective(now) && ListActions().Contains(action);

    public void Replace(Guid actorUserId, DateTimeOffset now) => Close(IsEffective(now) ? MatchmakerDelegationStatus.Replaced : MatchmakerDelegationStatus.Expired, actorUserId, now);

    public void Withdraw(Guid actorUserId, bool isMemberSide, DateTimeOffset now)
    {
        Close(MatchmakerDelegationStatus.Withdrawn, actorUserId, now);
        IsWithdrawnByMember = isMemberSide;
    }

    public void EndWithAssignment(AssignmentEnding ending) => Close(MatchmakerDelegationStatus.Ended, ending.ActorUserId, ending.Now);

    public void Expire(DateTimeOffset now) => Close(MatchmakerDelegationStatus.Expired, null, now);

    private void Close(MatchmakerDelegationStatus status, Guid? actorUserId, DateTimeOffset now) => (Status, EndedByUserId, EndedOn) = (status, actorUserId, now);
}
