using Matrimony.Chat.BusinessLogicServices.Mappers;
using Matrimony.Chat.Domain.Entities;
using Matrimony.Chat.Domain.Repositories;
using Matrimony.Chat.DTOs.Responses;

namespace Matrimony.Chat.BusinessLogicServices.Helpers;

public sealed class ConversationResponder(IConversationRepository conversations)
{
    public async Task<ConversationResponse> RespondAsync(Conversation conversation, Guid memberUserId, CancellationToken cancellationToken) =>
        conversation.MapToResponse(memberUserId, await conversations.ListPreferencesForConversationAsync(conversation.Id, cancellationToken));

    public async Task<IReadOnlyList<ConversationResponse>> ListAsync(Guid memberUserId, CancellationToken cancellationToken)
    {
        var preferences = (await conversations.ListPreferencesAcrossConversationsOfAsync(memberUserId, cancellationToken)).ToLookup(preference => preference.ConversationId);
        return (await conversations.ListForMemberAsync(memberUserId, cancellationToken)).Select(conversation => conversation.MapToResponse(memberUserId, preferences[conversation.Id])).ToList();
    }
}
