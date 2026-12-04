using Matrimony.SharedKernel;

namespace Matrimony.PrivacySafety.Domain.Entities;

public sealed class MemberBlock : AuditableEntity
{
    private MemberBlock()
    {
    }

    public Guid BlockerUserId { get; private set; }

    public Guid BlockedUserId { get; private set; }

    public string? Reason { get; private set; }

    public DateTimeOffset BlockedOn { get; private set; }

    public static MemberBlock Create(Guid blockerUserId, Guid blockedUserId, string? reason, DateTimeOffset now) =>
        new() { BlockerUserId = blockerUserId, BlockedUserId = blockedUserId, Reason = reason, BlockedOn = now };
}
