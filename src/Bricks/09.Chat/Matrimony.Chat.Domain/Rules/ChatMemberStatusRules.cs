using Matrimony.SharedKernel.Members;

namespace Matrimony.Chat.Domain.Rules;

public static class ChatMemberStatusRules
{
    public static bool IsStopped(string? status) => MemberStatusRules.IsStopped(status);

    public static bool AreBothActive(IReadOnlyDictionary<Guid, string> statuses, Guid memberUserId, Guid otherMemberUserId) =>
        !IsStopped(statuses.GetValueOrDefault(memberUserId)) && !IsStopped(statuses.GetValueOrDefault(otherMemberUserId));

    public static void EnsureBothActive(IReadOnlyDictionary<Guid, string> statuses, Guid memberUserId, Guid otherMemberUserId)
    {
        if (IsStopped(statuses.GetValueOrDefault(memberUserId))) throw ChatErrors.Restricted();
        if (IsStopped(statuses.GetValueOrDefault(otherMemberUserId))) throw ChatErrors.NotAvailable();
    }
}
