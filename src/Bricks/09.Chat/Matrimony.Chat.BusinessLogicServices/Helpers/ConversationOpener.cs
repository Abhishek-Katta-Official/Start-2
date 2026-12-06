using Matrimony.Chat.Domain.Entities;
using Matrimony.Chat.Domain.Repositories;
using Matrimony.Chat.Domain.Rules;
using Matrimony.Chat.Domain.Values;
using Matrimony.SharedKernel.Chat;

namespace Matrimony.Chat.BusinessLogicServices.Helpers;

public sealed class ConversationOpener(IConversationRepository conversations, IConversationNumberSequence numbers, ChatEligibility eligibility, ChatRecorder recorder, TimeProvider timeProvider)
{
    public async Task<Conversation> OpenOrFindAsync(Guid actorUserId, Guid memberUserId, Guid otherMemberUserId, CancellationToken cancellationToken)
    {
        await eligibility.EnsureCanChatAsync(memberUserId, otherMemberUserId, cancellationToken);
        return await conversations.FindOpenByPairAsync(memberUserId, otherMemberUserId, cancellationToken) ?? await OpenAsync(actorUserId, memberUserId, otherMemberUserId, cancellationToken);
    }

    private async Task<Conversation> OpenAsync(Guid actorUserId, Guid memberUserId, Guid otherMemberUserId, CancellationToken cancellationToken)
    {
        var conversation = Conversation.Open(await numbers.NextAsync(cancellationToken), memberUserId, otherMemberUserId, actorUserId, timeProvider.GetUtcNow());
        conversations.Add(conversation);
        AddPreferences(conversation);
        recorder.Raise(ChatEventTypes.ConversationOpened, conversation, memberUserId);
        return conversation;
    }

    private void AddPreferences(Conversation conversation)
    {
        conversations.AddPreference(ConversationPreference.Create(conversation.Id, conversation.MemberAUserId));
        conversations.AddPreference(ConversationPreference.Create(conversation.Id, conversation.MemberBUserId));
        conversations.AddHistory(ConversationStatusHistory.Record(conversation.Id, new ConversationStatusChange(null, conversation.Status, ChatReasons.Opened), conversation.OpenedByUserId, timeProvider.GetUtcNow()));
    }
}
