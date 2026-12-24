namespace Matrimony.SharedKernel.Members;

public static class MemberStatusRules
{
    private static readonly HashSet<string> StoppedStatuses = ["Inactive", "Suspended", "ClosureRequested", "DeletionRequested", "Closed", "Merged"];

    public static bool IsStopped(string? status) => status is not null && StoppedStatuses.Contains(status);

    public static bool IsEnded(string? status) => status is "Closed" or "Merged";
}
