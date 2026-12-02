using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Member.Domain.Entities;

public sealed class MemberTenant : AuditableEntity, ITenantScoped
{
    private MemberTenant()
    {
    }

    public Guid MemberId { get; private set; }

    public Guid TenantId { get; private set; }

    public TenantMembershipStatus MembershipStatus { get; private set; }

    public bool IsPrimary { get; private set; }

    public DateTimeOffset JoinedOn { get; private set; }

    public DateTimeOffset? LeftOn { get; private set; }

    public string? ExternalMemberReference { get; private set; }

    public Guid? CreatedByUserId { get; private set; }

    public bool IsActive => MembershipStatus == TenantMembershipStatus.Active;

    public static MemberTenant Join(Guid memberId, Guid tenantId, bool isPrimary, string? externalReference, ChangeContext context) => new()
    {
        MemberId = memberId,
        TenantId = tenantId,
        MembershipStatus = TenantMembershipStatus.Active,
        IsPrimary = isPrimary,
        JoinedOn = context.Now,
        ExternalMemberReference = externalReference,
        CreatedByUserId = context.ActorUserId
    };

    public void Leave(TenantMembershipStatus status, DateTimeOffset now) => (MembershipStatus, LeftOn, IsPrimary) = (status, now, false);

    public void ChangeExternalReference(string? externalReference) => ExternalMemberReference = externalReference;

    public void MoveTo(Guid memberId) => MemberId = memberId;

    public void MakeSecondary() => IsPrimary = false;
}
