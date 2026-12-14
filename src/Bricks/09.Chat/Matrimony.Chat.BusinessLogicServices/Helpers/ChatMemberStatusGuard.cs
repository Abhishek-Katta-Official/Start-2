using Matrimony.Chat.Domain.Rules;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Chat.BusinessLogicServices.Helpers;

public sealed class ChatMemberStatusGuard(IMemberStatusReader statuses)
{
    public async Task EnsureBothActiveAsync(Guid memberUserId, Guid otherMemberUserId, CancellationToken cancellationToken) =>
        ChatMemberStatusRules.EnsureBothActive(await ReadPairAsync(memberUserId, otherMemberUserId, cancellationToken) ?? throw ChatErrors.NotAvailable(), memberUserId, otherMemberUserId);

    public async Task<bool> AreBothActiveAsync(Guid memberUserId, Guid otherMemberUserId, CancellationToken cancellationToken) =>
        await ReadPairAsync(memberUserId, otherMemberUserId, cancellationToken) is { } pair && ChatMemberStatusRules.AreBothActive(pair, memberUserId, otherMemberUserId);

    private async Task<IReadOnlyDictionary<Guid, string>?> ReadPairAsync(Guid memberUserId, Guid otherMemberUserId, CancellationToken cancellationToken)
    {
        try
        {
            return await statuses.ListStatusesAsync([memberUserId, otherMemberUserId], cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return null;
        }
    }
}
