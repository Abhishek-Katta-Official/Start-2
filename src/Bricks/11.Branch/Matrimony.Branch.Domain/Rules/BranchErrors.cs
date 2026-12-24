using Matrimony.SharedKernel;

namespace Matrimony.Branch.Domain.Rules;

public static class BranchErrors
{
    public static BusinessRuleException Invalid(string reason, string message) => new($"branch.{reason}", message);

    public static BusinessRuleException NotFound() => Invalid("not_found", "We couldn't find this branch.");

    public static BusinessRuleException Forbidden() => Invalid("forbidden", "You can't do this for this branch.");

    public static BusinessRuleException Conflict() => Invalid("conflict", "Something changed in the meantime. Reload and try again.");

    public static BusinessRuleException CodeTaken() => Invalid("code_taken", "Another branch of this bureau already uses this code.");

    public static BusinessRuleException HeadOfficeTaken() => Invalid("head_office_taken", "This bureau already has an active head office.");

    public static BusinessRuleException InvalidTransition(string from, string to) => Invalid("invalid_transition", $"A branch that is {from} can't become {to}.");

    public static BusinessRuleException TransferNotFound() => Invalid("transfer_not_found", "We couldn't find this move.");

    public static BusinessRuleException TransferOpen() => Invalid("transfer_open", "There is already an open move for this member.");

    public static BusinessRuleException TransferClosed() => Invalid("transfer_closed", "This move has already been answered.");

    public static BusinessRuleException SamePerson() => Invalid("same_person", "Someone else has to accept a move you asked for.");

    public static BusinessRuleException Unavailable() => Invalid("unavailable", "This branch isn't open for members right now.");
}
