using Matrimony.SharedKernel;
using Matrimony.Tenant.Domain.Enums;
using Matrimony.Tenant.Domain.Rules;

namespace Matrimony.Tenant.Domain.Entities;

public sealed class TenantInvitation : AuditableEntity, ITenantScoped
{
    public const string OwnerRoleCode = "TENANT_ADMIN";

    private TenantInvitation()
    {
    }

    public Guid TenantId { get; private set; }

    public string Email { get; private set; } = string.Empty;

    public string RoleCode { get; private set; } = OwnerRoleCode;

    public string TokenHash { get; private set; } = string.Empty;

    public TenantInvitationStatus Status { get; private set; }

    public DateTimeOffset ExpiresOn { get; private set; }

    public Guid? InvitedByUserId { get; private set; }

    public Guid? AcceptedByUserId { get; private set; }

    public DateTimeOffset? AcceptedOn { get; private set; }

    public int SentCount { get; private set; }

    public DateTimeOffset LastSentOn { get; private set; }

    public static TenantInvitation Issue(Guid tenantId, string email, string roleCode, string tokenHash, Guid? invitedByUserId, DateTimeOffset now) => new()
    {
        TenantId = tenantId,
        Email = email.Trim().ToLowerInvariant(),
        RoleCode = roleCode,
        TokenHash = tokenHash,
        Status = TenantInvitationStatus.Pending,
        ExpiresOn = now.Add(InvitationTokens.Lifetime),
        InvitedByUserId = invitedByUserId,
        SentCount = 1,
        LastSentOn = now
    };

    public TenantInvitationStatus ReadStatus(DateTimeOffset now) =>
        Status == TenantInvitationStatus.Pending && ExpiresOn <= now ? TenantInvitationStatus.Expired : Status;

    public bool IsOpen(DateTimeOffset now) => ReadStatus(now) is TenantInvitationStatus.Pending or TenantInvitationStatus.Accepted;

    public void Resend(string tokenHash, DateTimeOffset now)
    {
        if (ReadStatus(now) is not (TenantInvitationStatus.Pending or TenantInvitationStatus.Expired)) throw TenantErrors.InvitationNotChangeable();
        (TokenHash, Status, ExpiresOn, SentCount, LastSentOn) = (tokenHash, TenantInvitationStatus.Pending, now.Add(InvitationTokens.Lifetime), SentCount + 1, now);
    }

    public void Revoke(DateTimeOffset now)
    {
        if (ReadStatus(now) != TenantInvitationStatus.Pending) throw TenantErrors.InvitationNotChangeable();
        Status = TenantInvitationStatus.Revoked;
    }

    public void Accept(Guid userId, DateTimeOffset now)
    {
        if (ReadStatus(now) != TenantInvitationStatus.Pending) throw TenantErrors.InvitationInvalid();
        (Status, AcceptedByUserId, AcceptedOn) = (TenantInvitationStatus.Accepted, userId, now);
    }
}
