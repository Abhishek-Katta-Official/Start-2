using Matrimony.SharedKernel;

namespace Matrimony.Member.Domain.Rules;

public static class LinkErrors
{
    public static BusinessRuleException AlreadyLinked() => new("member.user_already_linked", "This person is already linked to the member.");

    public static BusinessRuleException LastPrimaryManager() => new("member.last_primary_manager", "The member would be left without a primary manager. Make someone else primary first.");

    public static BusinessRuleException InvitationInvalid() => new("member.invitation_invalid", "The invitation code is not valid or has already been used.");

    public static BusinessRuleException LinkClosed() => new("member.link_closed", "This link has been revoked.");

    public static BusinessRuleException GrantBeyondOwnAccess() => new("member.grant_beyond_access", "You can't grant access you don't have.");

    public static BusinessRuleException OnlyMemberCanGive() => new("member.only_member_can_give", "Only the member can give someone full access or let them write in the member's name.");

    public static BusinessRuleException StaffRecipient() => new("member.staff_recipient", "Bureau staff can't be given access to a member by staff.");

    public static BusinessRuleException OwnLinkProtected() => new("member.own_link_protected", "Only the member or the bureau can change the member's own access.");

    public static BusinessRuleException GrantInactive() => new("member.grant_inactive", "This access grant has already ended.");

    public static BusinessRuleException ExpiryInPast() => new("member.expiry_in_past", "The expiry must be in the future.");
}
