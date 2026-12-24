using Matrimony.Chat.BusinessLogicServices.Helpers;
using Matrimony.Chat.BusinessLogicServices.Interfaces;
using Matrimony.Chat.BusinessLogicServices.Mappers;
using Matrimony.Chat.Domain.Entities;
using Matrimony.Chat.Domain.Repositories;
using Matrimony.Chat.Domain.Rules;
using Matrimony.Chat.DTOs.Requests;
using Matrimony.Chat.DTOs.Responses;

namespace Matrimony.Chat.BusinessLogicServices.Services;

public sealed class ChatMessageService(IChatMessageRepository messages, ConversationAccess access, MessageSender sender, ChatRecorder recorder, ChatCommitter committer, TimeProvider timeProvider) : IChatMessageService
{
    public const int DefaultPageSize = 30;

    public const int MaximumPageSize = 100;

    public async Task<ChatMessagePageResponse> ListAsync(Guid actorUserId, Guid? memberUserId, Guid conversationId, long? before, long? after, int? limit, CancellationToken cancellationToken)
    {
        var (conversation, member) = await access.RequireAsync(actorUserId, conversationId, memberUserId, cancellationToken);
        var take = Math.Clamp(limit ?? DefaultPageSize, 1, MaximumPageSize);
        var page = after is { } since ? await messages.ListAfterAsync(conversation.Id, since, take, cancellationToken) : await messages.ListBeforeAsync(conversation.Id, before, take, cancellationToken);
        return page.MapToPage(member, conversation);
    }

    public async Task<ChatMessageResponse> SendAsync(Guid actorUserId, Guid? memberUserId, Guid conversationId, SendMessageRequest request, CancellationToken cancellationToken)
    {
        var (conversation, member) = await access.RequireAsync(actorUserId, conversationId, memberUserId, cancellationToken);
        var message = await sender.SendAsync(conversation, member, actorUserId, request, cancellationToken);
        await committer.CommitAsync(cancellationToken);
        return message.MapToResponse(member);
    }

    public async Task<ChatMessageResponse> EditAsync(Guid actorUserId, Guid? memberUserId, Guid messageId, EditMessageRequest request, CancellationToken cancellationToken)
    {
        var (message, conversation, member) = await RequireMessageAsync(actorUserId, memberUserId, messageId, cancellationToken);
        message.Edit(member, request.Text, timeProvider.GetUtcNow());
        return await CommitRevisionAsync(message, conversation, member, cancellationToken);
    }

    public async Task<ChatMessageResponse> DeleteAsync(Guid actorUserId, Guid? memberUserId, Guid messageId, CancellationToken cancellationToken)
    {
        var (message, conversation, member) = await RequireMessageAsync(actorUserId, memberUserId, messageId, cancellationToken);
        message.Delete(member, timeProvider.GetUtcNow());
        conversation.RecordDeletion(message.Sequence);
        return await CommitRevisionAsync(message, conversation, member, cancellationToken);
    }

    private async Task<ChatMessageResponse> CommitRevisionAsync(ChatMessage message, Conversation conversation, Guid memberUserId, CancellationToken cancellationToken)
    {
        recorder.Raise(ChatRevisionEvents.MessageRevised, conversation, memberUserId, message.Sequence);
        await committer.CommitAsync(cancellationToken);
        return message.MapToResponse(memberUserId);
    }

    private async Task<(ChatMessage Message, Conversation Conversation, Guid MemberUserId)> RequireMessageAsync(Guid actorUserId, Guid? memberUserId, Guid messageId, CancellationToken cancellationToken)
    {
        var message = await messages.FindAsync(messageId, cancellationToken) ?? throw ChatErrors.NotFound();
        var (conversation, member) = await access.RequireAsync(actorUserId, message.ConversationId, memberUserId, cancellationToken);
        return (message, conversation, member);
    }
}
