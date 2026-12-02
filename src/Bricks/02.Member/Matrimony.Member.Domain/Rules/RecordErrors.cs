using Matrimony.SharedKernel;

namespace Matrimony.Member.Domain.Rules;

public static class RecordErrors
{
    public static BusinessRuleException SelfRelationship() => new("member.self_relationship", "A member can't be related to themselves.");

    public static BusinessRuleException DuplicateRelationship() => new("member.duplicate_relationship", "These members are already related.");

    public static BusinessRuleException TagAlreadyAssigned() => new("member.tag_assigned", "This tag is already assigned to the member.");

    public static BusinessRuleException TagUnavailable() => new("member.tag_unavailable", "Choose an active tag.");

    public static BusinessRuleException SystemDefinedProtected() => new("member.system_defined", "System-defined entries can't be renamed or deactivated.");

    public static BusinessRuleException CodeTaken() => new("member.code_taken", "This code is already in use.");

    public static BusinessRuleException SameMerge() => new("member.merge_same", "Choose two different members to merge.");

    public static BusinessRuleException MergeNotAllowed() => new("member.merge_not_allowed", "Only open, non-merged members can be merged.");

    public static BusinessRuleException OpenRequestExists() => new("member.request_open", "This member already has an open closure or deletion request.");

    public static BusinessRuleException RequestNotOpen() => new("member.request_not_open", "This request has already been decided.");

    public static BusinessRuleException ExternalReferenceTaken() => new("member.external_reference_taken", "This bureau reference is already used by another member of the bureau.");

    public static BusinessRuleException PrimaryTenantExists() => new("member.primary_tenant_exists", "The member already has an active primary bureau. Transfer instead.");

    public static BusinessRuleException TenantMembershipInactive() => new("member.tenant_membership_inactive", "The member's bureau membership is not active.");

    public static BusinessRuleException SameTenant() => new("member.same_tenant", "The member already belongs to this bureau.");

    public static BusinessRuleException SameBranch() => new("member.same_branch", "The member is already served by this branch.");

    public static BusinessRuleException ProtectedField(string propertyName) => new("member.field_protected", $"{propertyName} is managed by the system and can't be made editable or hidden.", [propertyName]);

    public static BusinessRuleException UnknownField(string propertyName) => new("member.field_unknown", $"{propertyName} is not a member field.", [propertyName]);

    public static BusinessRuleException SequenceInvalid() => new("member.sequence_invalid", "The prefix is required and the number length must be between 1 and 12.");
}
