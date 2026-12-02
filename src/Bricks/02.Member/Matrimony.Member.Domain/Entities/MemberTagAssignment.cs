using Matrimony.Member.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Member.Domain.Entities;

public sealed class MemberTagAssignment : AuditableEntity
{
    private MemberTagAssignment()
    {
    }

    public Guid MemberId { get; private set; }

    public Guid MemberTagId { get; private set; }

    public DateTimeOffset AssignedOn { get; private set; }

    public Guid AssignedByUserId { get; private set; }

    public DateTimeOffset? RemovedOn { get; private set; }

    public Guid? RemovedByUserId { get; private set; }

    public bool IsActive => RemovedOn is null;

    public static MemberTagAssignment Assign(Guid memberId, Guid tagId, ChangeContext context) => new()
    {
        MemberId = memberId,
        MemberTagId = tagId,
        AssignedOn = context.Now,
        AssignedByUserId = context.ActorUserId ?? Guid.Empty
    };

    public void Remove(ChangeContext context) => (RemovedOn, RemovedByUserId) = (RemovedOn ?? context.Now, RemovedByUserId ?? context.ActorUserId);

    public void MoveTo(Guid memberId) => MemberId = memberId;
}
