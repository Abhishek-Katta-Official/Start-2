using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Rules;
using Matrimony.Member.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Member.Domain.Entities;

public sealed class MemberAccessGrant : AuditableEntity
{
    private MemberAccessGrant()
    {
    }

    public Guid MemberId { get; private set; }

    public Guid IdentityUserId { get; private set; }

    public MemberAccessScope AccessScope { get; private set; }

    public DateTimeOffset GrantedOn { get; private set; }

    public DateTimeOffset? ExpiresOn { get; private set; }

    public DateTimeOffset? RevokedOn { get; private set; }

    public Guid GrantedByUserId { get; private set; }

    public Guid? RevokedByUserId { get; private set; }

    public string? Reason { get; private set; }

    public static MemberAccessGrant Grant(Guid memberId, Guid identityUserId, MemberAccessScope scope, DateTimeOffset? expiresOn, string? reason, ChangeContext context) =>
        expiresOn is { } expiry && expiry <= context.Now
            ? throw LinkErrors.ExpiryInPast()
            : new() { MemberId = memberId, IdentityUserId = identityUserId, AccessScope = scope, GrantedOn = context.Now, ExpiresOn = expiresOn, GrantedByUserId = context.ActorUserId ?? Guid.Empty, Reason = reason };

    public bool IsEffective(DateTimeOffset now) => RevokedOn is null && (ExpiresOn is null || ExpiresOn > now);

    public void Revoke(ChangeContext context)
    {
        if (!IsEffective(context.Now)) throw LinkErrors.GrantInactive();
        (RevokedOn, RevokedByUserId) = (context.Now, context.ActorUserId);
    }

    public void MoveTo(Guid memberId) => MemberId = memberId;

    public bool Covers(MemberAccessScope required, DateTimeOffset now) => IsEffective(now) && AccessScopeRules.Covers(AccessScope, required);
}
