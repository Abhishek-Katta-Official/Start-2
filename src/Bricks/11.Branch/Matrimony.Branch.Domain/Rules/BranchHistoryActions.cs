using Matrimony.Branch.Domain.Enums;

namespace Matrimony.Branch.Domain.Rules;

public static class BranchHistoryActions
{
    public const string Created = "created";
    public const string DetailsChanged = "details_changed";
    public const string HoursChanged = "hours_changed";
    public const string Activate = "activated";
    public const string Suspend = "suspended";
    public const string Close = "closed";

    private static readonly IReadOnlyDictionary<string, string> Titles = new Dictionary<string, string>
    {
        [Created] = "Branch added",
        [DetailsChanged] = "Details changed",
        [HoursChanged] = "Opening hours changed",
        [Activate] = "Opened for members",
        [Suspend] = "Suspended",
        [Close] = "Closed",
    };

    public static string For(BranchAction action) => action switch
    {
        BranchAction.Activate => Activate,
        BranchAction.Suspend => Suspend,
        _ => Close
    };

    public static string DescribeTitle(string action) => Titles.GetValueOrDefault(action, action);
}
