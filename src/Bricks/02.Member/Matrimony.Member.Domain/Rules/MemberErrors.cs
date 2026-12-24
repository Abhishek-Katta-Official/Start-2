using Matrimony.Member.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Member.Domain.Rules;

public static class MemberErrors
{
    public static BusinessRuleException NotFound() => new("member.not_found", "The member could not be found.");

    public static BusinessRuleException NotStarted() => new("member.not_started", "Start your profile first by choosing who it is for.");

    public static BusinessRuleException Forbidden() => new("member.forbidden", "You are not allowed to do this for this member.");

    public static BusinessRuleException InvalidTransition(MemberAccountStatus from, LifecycleAction action) =>
        new("member.invalid_transition", $"A {from} member can't be changed with {action}.", [from.ToString(), action.ToString()]);

    public static BusinessRuleException ReasonRequired() => new("member.reason_required", "Give a reason code for this change.");

    public static BusinessRuleException Terminal() => new("member.terminal", "Closed or merged memberships can't be changed.");

    public static BusinessRuleException AlreadyRegistered(string memberNumber) =>
        new("member.already_registered", "This person already has a membership.", [memberNumber]);

    public static BusinessRuleException ConsentRequired() => new("member.consent_required", "Accept the terms and the privacy policy to register.");

    public static BusinessRuleException SourceUnavailable() => new("member.source_unavailable", "Choose an active registration source.");

    public static BusinessRuleException BranchOutsideTenant() => new("member.branch_outside_tenant", "The branch doesn't belong to the member's bureau. Use a tenant transfer instead.");

    public static BusinessRuleException MoveNeedsRequest() => new("member.move_needs_request", "This member already belongs to another branch. Ask that the member is moved, so the new branch can accept.");

    public static BusinessRuleException BranchChanged() => new("member.branch_changed", "The member has changed branch in the meantime.");

    public static BusinessRuleException TenantUnavailable() => new("member.tenant_unavailable", "Choose an active bureau you are allowed to work for.");

    public static BusinessRuleException ConcurrentChange() => new("member.concurrent_change", "Someone else changed this member. Reload and try again.");
}
