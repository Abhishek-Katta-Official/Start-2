using Matrimony.SharedKernel;

namespace Matrimony.Matchmaker.Domain.Rules;

public static class MatchmakerErrors
{
    public const string PermissionWithdrawnCode = "matchmaker.permission_withdrawn";

    public static BusinessRuleException Invalid(string reason, string message) => new($"matchmaker.{reason}", message);

    public static BusinessRuleException NotFound() => Invalid("not_found", "We couldn't find this. The matchmaker may no longer look after this member.");

    public static BusinessRuleException Forbidden() => Invalid("forbidden", "You can't do this for this member.");

    public static BusinessRuleException Conflict(string message = "Something changed in the meantime. Reload and try again.") => Invalid("conflict", message);

    public static BusinessRuleException CapacityReached() => Invalid("capacity_reached", "This matchmaker can't take more members right now. Choose another one, or ask the bureau.");

    public static BusinessRuleException PermissionWithdrawn() => new(PermissionWithdrawnCode, "The member withdrew their permission. Only the member can give it again.");

    public static BusinessRuleException ProposalClosed() => Invalid("proposal_closed", "This proposed match is closed.");

    public static BusinessRuleException ProposalOpen() => Invalid("proposal_open", "The member already has this match to answer.");

    public static BusinessRuleException CandidateUnavailable() => Invalid("candidate_unavailable", "This profile can't be proposed to this member.");
}
