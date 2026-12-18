namespace Matrimony.Chat.Domain.Rules;

public static class ChatMemberStatusRules
{
    private static readonly HashSet<string> StoppedStatuses = ["Inactive", "Suspended", "ClosureRequested", "DeletionRequested", "Closed", "Merged"];

    public static bool IsStopped(string? status) => status is not null && StoppedStatuses.Contains(status);

    public static bool AreBothActive(IReadOnlyDictionary<Guid, string> statuses, Guid memberUserId, Guid otherMemberUserId) =>
        !IsStopped(statuses.GetValueOrDefault(memberUserId)) && !IsStopped(statuses.GetValueOrDefault(otherMemberUserId));

    public static void EnsureBothActive(IReadOnlyDictionary<Guid, string> statuses, Guid memberUserId, Guid otherMemberUserId)
    {
        if (IsStopped(statuses.GetValueOrDefault(memberUserId))) throw ChatErrors.Restricted();
        if (IsStopped(statuses.GetValueOrDefault(otherMemberUserId))) throw ChatErrors.NotAvailable();
    }
}
