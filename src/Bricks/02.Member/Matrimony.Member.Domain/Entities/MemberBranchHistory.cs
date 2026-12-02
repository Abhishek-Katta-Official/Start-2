using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Member.Domain.Entities;

public sealed class MemberBranchHistory : AuditableEntity
{
    private MemberBranchHistory()
    {
    }

    public Guid MemberTenantId { get; private set; }

    public Guid MemberId { get; private set; }

    public Guid BranchId { get; private set; }

    public DateTimeOffset AssignedOn { get; private set; }

    public DateTimeOffset? UnassignedOn { get; private set; }

    public BranchAssignmentReason AssignmentReason { get; private set; }

    public string? Remarks { get; private set; }

    public Guid AssignedByUserId { get; private set; }

    public bool IsCurrent => UnassignedOn is null;

    public static MemberBranchHistory Assign(MemberTenant membership, Guid branchId, BranchAssignmentReason reason, string? remarks, ChangeContext context) => new()
    {
        MemberTenantId = membership.Id,
        MemberId = membership.MemberId,
        BranchId = branchId,
        AssignedOn = context.Now,
        AssignmentReason = reason,
        Remarks = remarks,
        AssignedByUserId = context.ActorUserId ?? Guid.Empty
    };

    public void Unassign(DateTimeOffset now) => UnassignedOn = now;

    public void MoveTo(Guid memberId) => MemberId = memberId;
}
