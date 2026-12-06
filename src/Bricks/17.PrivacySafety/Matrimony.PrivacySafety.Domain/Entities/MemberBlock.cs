using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.PrivacySafety.Domain.Entities;

public sealed class MemberBlock : AuditableEntity
{
    private MemberBlock()
    {
    }

    public Guid BlockerUserId { get; private set; }

    public Guid BlockedUserId { get; private set; }

    public BlockStatus Status { get; private set; }

    public BlockReasonCode? ReasonCode { get; private set; }

    public string? Reason { get; private set; }

    public DateTimeOffset BlockedOn { get; private set; }

    public DateTimeOffset? RevokedOn { get; private set; }

    public Guid? RevokedByUserId { get; private set; }

    public bool IsActive => Status == BlockStatus.Active;

    public static MemberBlock Create(Guid blockerUserId, Guid blockedUserId, BlockReasonCode? reasonCode, string? reason, DateTimeOffset now) =>
        new() { BlockerUserId = blockerUserId, BlockedUserId = blockedUserId, Status = BlockStatus.Active, ReasonCode = reasonCode, Reason = reason, BlockedOn = now };

    public bool Reinstate(BlockReasonCode? reasonCode, string? reason, DateTimeOffset now)
    {
        if (IsActive) return false;
        (Status, ReasonCode, Reason, BlockedOn, RevokedOn, RevokedByUserId) = (BlockStatus.Active, reasonCode, reason, now, null, null);
        return true;
    }

    public bool Revoke(Guid actorUserId, DateTimeOffset now)
    {
        if (!IsActive) return false;
        (Status, RevokedOn, RevokedByUserId) = (BlockStatus.Revoked, now, actorUserId);
        return true;
    }
}
