using Matrimony.Chat.Domain.Entities;
using Matrimony.Chat.Domain.Repositories;
using Matrimony.Chat.Domain.Rules;
using Matrimony.Chat.DTOs.Requests;
using Matrimony.SharedKernel.Safety;

namespace Matrimony.Chat.BusinessLogicServices.Helpers;

public sealed class ChatReporter(IConversationRepository conversations, IChatMessageRepository messages, ISafetyReportSubmitter reports, TimeProvider timeProvider)
{
    public async Task<Guid> ReportAsync(Conversation conversation, Guid memberUserId, Guid actorUserId, ReportConversationRequest request, CancellationToken cancellationToken)
    {
        await EnsureMessageBelongsAsync(conversation, request.MessageId, cancellationToken);
        var reportId = await reports.SubmitAsync(new SafetyReportCommand(memberUserId, conversation.OtherMember(memberUserId), request.ReportType, "Message", request.MessageId ?? conversation.Id, request.Description), cancellationToken);
        conversations.AddReportReference(ChatReportReference.Record(conversation.Id, request.MessageId, reportId, actorUserId, timeProvider.GetUtcNow()));
        return reportId;
    }

    private async Task EnsureMessageBelongsAsync(Conversation conversation, Guid? messageId, CancellationToken cancellationToken)
    {
        if (messageId is not { } id) return;
        if ((await messages.FindAsync(id, cancellationToken))?.ConversationId != conversation.Id) throw ChatErrors.NotFound();
    }
}
