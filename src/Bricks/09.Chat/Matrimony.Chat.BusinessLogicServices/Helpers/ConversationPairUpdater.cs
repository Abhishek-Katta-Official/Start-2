using Matrimony.Chat.Domain.Entities;
using Matrimony.Chat.Domain.Enums;
using Matrimony.Chat.Domain.Repositories;
using Matrimony.Chat.Domain.Rules;

namespace Matrimony.Chat.BusinessLogicServices.Helpers;

public sealed class ConversationPairUpdater(IConversationRepository conversations, ChatRecorder recorder, ChatCommitter committer, TimeProvider timeProvider)
{
    public async Task MoveAsync(Guid memberUserId, Guid otherMemberUserId, ConversationStatus target, string reason, Func<Conversation, bool> applies, CancellationToken cancellationToken)
    {
        var conversation = await conversations.FindOpenByPairAsync(memberUserId, otherMemberUserId, cancellationToken);
        if (conversation is null || !applies(conversation) || !ConversationLifecycle.CanMove(conversation.Status, target)) return;
        recorder.RecordStatus(conversation, conversation.MoveTo(target, reason, timeProvider.GetUtcNow()), null);
        await committer.CommitAsync(cancellationToken);
    }
}
