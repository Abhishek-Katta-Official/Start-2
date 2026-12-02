using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Rules;
using Matrimony.Member.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Member.Domain.Entities;

public sealed class MemberRelationship : AuditableEntity
{
    private MemberRelationship()
    {
    }

    public Guid MemberId { get; private set; }

    public Guid RelatedMemberId { get; private set; }

    public MemberRelationshipType RelationshipType { get; private set; }

    public MemberRelationshipStatus Status { get; private set; }

    public bool IsVerified { get; private set; }

    public Guid? CreatedByUserId { get; private set; }

    public bool IsOpen => Status is MemberRelationshipStatus.Pending or MemberRelationshipStatus.Confirmed;

    public static MemberRelationship Propose(Guid memberId, Guid relatedMemberId, MemberRelationshipType type, ChangeContext context) =>
        memberId == relatedMemberId
            ? throw RecordErrors.SelfRelationship()
            : new() { MemberId = memberId, RelatedMemberId = relatedMemberId, RelationshipType = type, Status = MemberRelationshipStatus.Pending, CreatedByUserId = context.ActorUserId };

    public void Decide(MemberRelationshipStatus status)
    {
        if (!IsOpen) throw RecordErrors.RequestNotOpen();
        Status = status;
    }

    public void MarkVerified(bool isVerified) => IsVerified = isVerified;

    public MemberRelationshipType TypeSeenFrom(Guid memberId) => memberId == MemberId ? RelationshipType : RelationshipRules.Reciprocal(RelationshipType);

    public Guid OtherMemberId(Guid memberId) => memberId == MemberId ? RelatedMemberId : MemberId;

    public void Repoint(Guid fromMemberId, Guid toMemberId) =>
        (MemberId, RelatedMemberId) = (MemberId == fromMemberId ? toMemberId : MemberId, RelatedMemberId == fromMemberId ? toMemberId : RelatedMemberId);
}
