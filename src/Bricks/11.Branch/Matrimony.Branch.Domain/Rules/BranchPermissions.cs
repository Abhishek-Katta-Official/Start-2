using Matrimony.Branch.Domain.Enums;

namespace Matrimony.Branch.Domain.Rules;

public static class BranchPermissions
{
    public const string View = "BRANCH.VIEW.ASSIGNED";
    public const string Create = "BRANCH.CREATE";
    public const string Update = "BRANCH.UPDATE";
    public const string Activate = "BRANCH.ACTIVATE";
    public const string Suspend = "BRANCH.SUSPEND";
    public const string Close = "BRANCH.CLOSE";
    public const string RequestTransfer = "BRANCH.MEMBER.TRANSFER.REQUEST";
    public const string ApproveTransfer = "BRANCH.MEMBER.TRANSFER.APPROVE";

    public static string For(BranchAction action) => action switch
    {
        BranchAction.Activate => Activate,
        BranchAction.Suspend => Suspend,
        _ => Close
    };
}
