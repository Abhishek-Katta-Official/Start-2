using Matrimony.Chat.Domain.Entities;
using Matrimony.Chat.Domain.Repositories;
using Matrimony.Chat.Domain.Rules;

namespace Matrimony.Chat.BusinessLogicServices.Helpers;

public sealed class ConversationAccess(IConversationRepository conversations, ChatActorResolver actors)
{
    public async Task<(Conversation Conversation, Guid MemberUserId)> RequireAsync(Guid actorUserId, Guid conversationId, Guid? memberUserId, CancellationToken cancellationToken)
    {
        var member = await actors.ResolveMemberAsync(actorUserId, memberUserId, cancellationToken);
        var conversation = await conversations.FindAsync(conversationId, cancellationToken);
        return conversation is not null && conversation.Involves(member) ? (conversation, member) : throw ChatErrors.NotFound();
    }

    public async Task<ConversationPreference> RequirePreferenceAsync(Conversation conversation, Guid memberUserId, CancellationToken cancellationToken) =>
        await conversations.FindPreferenceAsync(conversation.Id, memberUserId, cancellationToken) ?? throw ChatErrors.NotFound();
}
