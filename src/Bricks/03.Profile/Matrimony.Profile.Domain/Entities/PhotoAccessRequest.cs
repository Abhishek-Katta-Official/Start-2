using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Rules;
using Matrimony.SharedKernel;

namespace Matrimony.Profile.Domain.Entities;

public sealed class PhotoAccessRequest : AuditableEntity
{
    private PhotoAccessRequest()
    {
    }

    public Guid OwnerUserId { get; private set; }

    public Guid ProfileId { get; private set; }

    public Guid RequesterUserId { get; private set; }

    public Guid RequestedByUserId { get; private set; }

    public PhotoAccessRequestStatus Status { get; private set; }

    public DateTimeOffset RequestedOn { get; private set; }

    public DateTimeOffset? DecidedOn { get; private set; }

    public Guid? DecidedByUserId { get; private set; }

    public bool IsOpen => PhotoAccessRequestLifecycle.IsOpen(Status);

    public static PhotoAccessRequest Create(MemberProfile profile, Guid requesterUserId, Guid requestedByUserId, DateTimeOffset now) => new()
    {
        OwnerUserId = profile.OwnerUserId,
        ProfileId = profile.Id,
        RequesterUserId = requesterUserId,
        RequestedByUserId = requestedByUserId,
        Status = PhotoAccessRequestStatus.Pending,
        RequestedOn = now
    };

    public void Approve(Guid actorUserId, DateTimeOffset now) => MoveTo(PhotoAccessRequestStatus.Approved, actorUserId, now);

    public void Decline(Guid actorUserId, DateTimeOffset now) => MoveTo(PhotoAccessRequestStatus.Declined, actorUserId, now);

    public void Withdraw(Guid actorUserId, DateTimeOffset now) => MoveTo(PhotoAccessRequestStatus.Withdrawn, actorUserId, now);

    public void Revoke(Guid actorUserId, DateTimeOffset now) => MoveTo(PhotoAccessRequestStatus.Revoked, actorUserId, now);

    public bool CloseForBlock(DateTimeOffset now)
    {
        if (!IsOpen) return false;
        (Status, DecidedOn, DecidedByUserId) = (PhotoAccessRequestStatus.Revoked, now, null);
        return true;
    }

    public bool BelongsTo(Guid memberUserId, PhotoRequestDirection direction) =>
        (direction == PhotoRequestDirection.Incoming ? OwnerUserId : RequesterUserId) == memberUserId;

    public Guid CounterpartOf(PhotoRequestDirection direction) =>
        direction == PhotoRequestDirection.Incoming ? RequesterUserId : OwnerUserId;

    private void MoveTo(PhotoAccessRequestStatus target, Guid actorUserId, DateTimeOffset now)
    {
        PhotoAccessRequestLifecycle.EnsureCanMove(Status, target);
        (Status, DecidedOn, DecidedByUserId) = (target, now, actorUserId);
    }
}
