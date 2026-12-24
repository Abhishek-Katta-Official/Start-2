namespace Matrimony.Matchmaker.Domain.Rules;

public static class AssignmentReasons
{
    public const string ChosenByMember = "Chosen by the member.";
    public const string ChosenByBureau = "Assigned by the bureau.";
    public const string CarriedOver = "Carried over from the earlier record.";
    public const string Repaired = "Completed after an interrupted change.";
    public const string ReplacedByMember = "The member chose another matchmaker.";
    public const string ReplacedByBureau = "The bureau assigned another matchmaker.";
    public const string LeftByMember = "The member left the bureau service.";
    public const string LeftByBureau = "The bureau ended the service.";
    public const string MembershipClosed = "The membership was closed.";
    public const string BranchChanged = "The member moved to another branch.";
    public const string Removed = "Removed at the member's request.";
}
