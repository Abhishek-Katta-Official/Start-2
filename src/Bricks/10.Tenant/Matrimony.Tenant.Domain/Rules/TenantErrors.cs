using Matrimony.SharedKernel;
using Matrimony.Tenant.Domain.Enums;

namespace Matrimony.Tenant.Domain.Rules;

public static class TenantErrors
{
    public static BusinessRuleException NotFound() => new("tenant.not_found", "That bureau (tenant) was not found.");

    public static BusinessRuleException Forbidden() => new("tenant.forbidden", "You don't have access to this bureau (tenant).");

    public static BusinessRuleException CodeInvalid() => new("tenant.code_invalid", "The tenant code must be 3 to 16 capital letters, digits or hyphens and start with a letter or digit.");

    public static BusinessRuleException CodeTaken(string code) => new("tenant.code_taken", $"The tenant code {code} is already used.");

    public static BusinessRuleException DetailsInvalid(IReadOnlyList<string> problems) => new("tenant.details_invalid", "Some tenant details are missing or invalid.", problems);

    public static BusinessRuleException InvalidTransition(BureauTenantStatus from, TenantLifecycleAction action) =>
        new("tenant.invalid_transition", $"A tenant that is {from} can't be changed with {action}.");

    public static BusinessRuleException ReasonRequired() => new("tenant.reason_required", "Give a reason for this change.");

    public static BusinessRuleException NotReady(IReadOnlyList<string> missing) => new("tenant.not_ready", "The tenant is not ready to be activated.", missing);

    public static BusinessRuleException ConcurrentChange() => new("tenant.concurrent_change", "Someone else changed this tenant. Reload and try again.");

    public static BusinessRuleException Conflict() => new("tenant.conflict", "This change conflicts with another record. Reload and try again.");

    public static BusinessRuleException InvitationNotFound() => new("tenant.invitation_not_found", "That invitation was not found.");

    public static BusinessRuleException InvitationInvalid() => new("tenant.invitation_invalid", "This invitation has expired, was revoked or was already used.");

    public static BusinessRuleException InvitationNotChangeable() => new("tenant.invitation_not_changeable", "Only pending or expired invitations can be resent, and only pending ones revoked.");

    public static BusinessRuleException ClosureNotConfirmed() => new("tenant.closure_not_confirmed", "Confirm that the export, retention and legal-hold checks are complete before closing the tenant.");

    public static BusinessRuleException Closed() => new("tenant.closed", "This tenant is closed and can no longer be changed.");

    public static BusinessRuleException ProvisioningNotFound() => new("tenant.provisioning_not_found", "This tenant has no provisioning job.");
}
