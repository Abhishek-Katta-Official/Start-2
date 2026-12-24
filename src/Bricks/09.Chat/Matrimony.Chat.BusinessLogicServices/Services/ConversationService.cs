using Matrimony.Chat.BusinessLogicServices.Helpers;
using Matrimony.Chat.BusinessLogicServices.Interfaces;
using Matrimony.Chat.Domain.Enums;
using Matrimony.Chat.Domain.Repositories;
using Matrimony.Chat.Domain.Rules;
using Matrimony.Chat.DTOs.Requests;
using Matrimony.Chat.DTOs.Responses;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Chat.BusinessLogicServices.Services;

public sealed class ConversationService(
    IConversationRepository conversations,
    IChatMessageRepository messages,
    ChatActorResolver actors,
    ConversationAccess access,
    ConversationOpener opener,
    ChatRecorder recorder,
    ChatReporter reporter,
    ChatCommitter committer,
    ChatReceiptRecorder receipts,
    ChatNotificationClearer notifications,
    ConversationResponder responder,
    TimeProvider timeProvider) : IConversationService
{
    public async Task<ConversationResponse> OpenAsync(Guid actorUserId, Guid? memberUserId, OpenConversationRequest request, CancellationToken cancellationToken)
    {
        var member = await actors.ResolveMemberAsync(actorUserId, memberUserId, cancellationToken);
        var conversation = await opener.OpenOrFindAsync(actorUserId, member, request.OtherMemberUserId, cancellationToken);
        await committer.CommitAsync(cancellationToken);
        return await responder.RespondAsync(conversation, member, cancellationToken);
    }

    public async Task<IReadOnlyList<ConversationResponse>> ListAsync(Guid actorUserId, Guid? memberUserId, CancellationToken cancellationToken) =>
        await responder.ListAsync(await actors.ResolveMemberAsync(actorUserId, memberUserId, cancellationToken), cancellationToken);

    public async Task<ConversationResponse> FindAsync(Guid actorUserId, Guid? memberUserId, Guid conversationId, CancellationToken cancellationToken)
    {
        var (conversation, member) = await access.RequireAsync(actorUserId, conversationId, memberUserId, cancellationToken);
        return await responder.RespondAsync(conversation, member, cancellationToken);
    }

    public async Task<ConversationResponse> MarkReadAsync(Guid actorUserId, Guid? memberUserId, Guid conversationId, MarkReadRequest request, CancellationToken cancellationToken)
    {
        var (conversation, member) = await access.RequireAsync(actorUserId, conversationId, memberUserId, cancellationToken);
        var preference = await access.RequirePreferenceAsync(conversation, member, cancellationToken);
        receipts.MarkRead(conversation, preference, request.UpToSequence);
        await committer.CommitAsync(cancellationToken);
        await notifications.ClearWhenAllReadAsync(preference, cancellationToken);
        return await responder.RespondAsync(conversation, member, cancellationToken);
    }

    public async Task<ConversationResponse> MarkDeliveredAsync(Guid actorUserId, Guid? memberUserId, Guid conversationId, MarkDeliveredRequest request, CancellationToken cancellationToken)
    {
        var (conversation, member) = await access.RequireAsync(actorUserId, conversationId, memberUserId, cancellationToken);
        receipts.MarkDelivered(conversation, await access.RequirePreferenceAsync(conversation, member, cancellationToken), request.UpToSequence);
        await committer.CommitAsync(cancellationToken);
        return await responder.RespondAsync(conversation, member, cancellationToken);
    }

    public async Task<ConversationResponse> UpdatePreferencesAsync(Guid actorUserId, Guid? memberUserId, Guid conversationId, ConversationPreferenceRequest request, CancellationToken cancellationToken)
    {
        var (conversation, member) = await access.RequireAsync(actorUserId, conversationId, memberUserId, cancellationToken);
        var preference = await access.RequirePreferenceAsync(conversation, member, cancellationToken);
        preference.Apply(request.IsMuted, request.IsArchived, request.IsPinned);
        await committer.CommitAsync(cancellationToken);
        return await responder.RespondAsync(conversation, member, cancellationToken);
    }

    public async Task<ConversationResponse> CloseAsync(Guid actorUserId, Guid? memberUserId, Guid conversationId, CloseConversationRequest request, CancellationToken cancellationToken)
    {
        var (conversation, member) = await access.RequireAsync(actorUserId, conversationId, memberUserId, cancellationToken);
        var reason = request.Reason.TrimToNull() is { } text ? $"{ChatReasons.ClosedByMember}: {(text.Length > 150 ? text[..150] : text)}" : ChatReasons.ClosedByMember;
        recorder.RecordStatus(conversation, conversation.MoveTo(ConversationStatus.Closed, reason, timeProvider.GetUtcNow()), actorUserId);
        await committer.CommitAsync(cancellationToken);
        return await responder.RespondAsync(conversation, member, cancellationToken);
    }

    public async Task<ChatReportResponse> ReportAsync(Guid actorUserId, Guid? memberUserId, Guid conversationId, ReportConversationRequest request, CancellationToken cancellationToken)
    {
        var (conversation, member) = await access.RequireAsync(actorUserId, conversationId, memberUserId, cancellationToken);
        var reportId = await reporter.ReportAsync(conversation, member, actorUserId, request, cancellationToken);
        await committer.CommitAsync(cancellationToken);
        return new ChatReportResponse(reportId);
    }

    public async Task<ChatStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        new(await conversations.CountAsync(cancellationToken), await messages.CountAsync(cancellationToken));
}
