using Matrimony.Branch.Domain.Enums;

namespace Matrimony.Branch.Domain.Rules;

public static class BranchLifecycle
{
    private static readonly IReadOnlyDictionary<(BureauBranchStatus From, BranchAction Action), BureauBranchStatus> Transitions = new Dictionary<(BureauBranchStatus, BranchAction), BureauBranchStatus>
    {
        [(BureauBranchStatus.Draft, BranchAction.Activate)] = BureauBranchStatus.Active,
        [(BureauBranchStatus.Suspended, BranchAction.Activate)] = BureauBranchStatus.Active,
        [(BureauBranchStatus.Active, BranchAction.Suspend)] = BureauBranchStatus.Suspended,
        [(BureauBranchStatus.Draft, BranchAction.Close)] = BureauBranchStatus.Closed,
        [(BureauBranchStatus.Active, BranchAction.Close)] = BureauBranchStatus.Closed,
        [(BureauBranchStatus.Suspended, BranchAction.Close)] = BureauBranchStatus.Closed,
    };

    public static BureauBranchStatus Resolve(BureauBranchStatus from, BranchAction action) =>
        Transitions.TryGetValue((from, action), out var status) ? status : throw BranchErrors.InvalidTransition(Describe(from), DescribeTarget(action));

    public static IReadOnlyList<BranchAction> ListActions(BureauBranchStatus status) =>
        Enum.GetValues<BranchAction>().Where(action => Transitions.ContainsKey((status, action))).ToList();

    public static bool NeedsReason(BranchAction action) => action != BranchAction.Activate;

    private static string Describe(BureauBranchStatus status) => status == BureauBranchStatus.Draft ? "a draft" : status.ToString().ToLowerInvariant();

    private static string DescribeTarget(BranchAction action) => action switch
    {
        BranchAction.Activate => "active",
        BranchAction.Suspend => "suspended",
        _ => "closed"
    };
}
