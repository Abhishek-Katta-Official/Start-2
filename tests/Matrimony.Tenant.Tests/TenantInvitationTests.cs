using Matrimony.SharedKernel;
using Matrimony.Tenant.Domain.Entities;
using Matrimony.Tenant.Domain.Enums;
using Matrimony.Tenant.Domain.Rules;

namespace Matrimony.Tenant.Tests;

public sealed class TenantInvitationTests
{
    [Fact]
    public void Only_the_token_hash_is_stored()
    {
        var token = InvitationTokens.Create();

        var invitation = TenantInvitation.Issue(Guid.NewGuid(), "Owner@Example.com", TenantInvitation.OwnerRoleCode, InvitationTokens.Hash(token), null, TenantTestData.Now);

        Assert.NotEqual(token, invitation.TokenHash);
        Assert.Equal(64, invitation.TokenHash.Length);
        Assert.Equal(InvitationTokens.Hash(token), invitation.TokenHash);
        Assert.Equal("owner@example.com", invitation.Email);
    }

    [Fact]
    public void Tokens_are_unique()
    {
        Assert.NotEqual(InvitationTokens.Create(), InvitationTokens.Create());
    }

    [Fact]
    public void Expired_invitation_cannot_be_accepted()
    {
        var invitation = TenantTestData.PendingInvitation();
        var later = TenantTestData.Now.AddDays(8);

        Assert.Equal(TenantInvitationStatus.Expired, invitation.ReadStatus(later));
        Assert.Equal("tenant.invitation_invalid", Assert.Throws<BusinessRuleException>(() => invitation.Accept(Guid.NewGuid(), later)).Code);
    }

    [Fact]
    public void Expired_invitation_can_be_resent_with_a_new_token()
    {
        var invitation = TenantTestData.PendingInvitation();
        var later = TenantTestData.Now.AddDays(8);

        invitation.Resend("HASH2", later);

        Assert.Equal((TenantInvitationStatus.Pending, "HASH2", 2), (invitation.ReadStatus(later), invitation.TokenHash, invitation.SentCount));
    }

    [Fact]
    public void Accepted_invitation_cannot_be_used_again_or_revoked()
    {
        var invitation = TenantInvitation.Issue(Guid.NewGuid(), "owner@example.com", TenantInvitation.OwnerRoleCode, "HASH", null, TenantTestData.Now);
        var userId = Guid.NewGuid();

        invitation.Accept(userId, TenantTestData.Now);

        Assert.Equal(userId, invitation.AcceptedByUserId);
        Assert.Throws<BusinessRuleException>(() => invitation.Accept(userId, TenantTestData.Now));
        Assert.Equal("tenant.invitation_not_changeable", Assert.Throws<BusinessRuleException>(() => invitation.Revoke(TenantTestData.Now)).Code);
    }

    [Fact]
    public void Invalid_invitation_email_is_rejected()
    {
        Assert.Equal("tenant.invitation_email_invalid", Assert.Throws<BusinessRuleException>(() => InvitationRules.NormalizeEmail("not-an-email")).Code);
    }

    [Fact]
    public void Closing_tenants_do_not_accept_invitations()
    {
        var tenant = TenantTestData.ActiveTenant();
        tenant.Apply(TenantLifecycleAction.RequestClosure, "Closing", TenantTestData.Now);

        Assert.False(InvitationRules.AcceptsInvitations(tenant));
        Assert.False(InvitationRules.AcceptsInvitations(null));
        Assert.True(InvitationRules.AcceptsInvitations(TenantTestData.ProvisionedTenant()));
    }
}
