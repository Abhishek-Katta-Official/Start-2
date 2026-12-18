using Matrimony.Chat.DTOs.Requests;
using Matrimony.Chat.DTOs.Responses;

namespace Matrimony.Chat.BusinessLogicServices.Interfaces;

public interface IConversationService
{
    Task<ConversationResponse> OpenAsync(Guid actorUserId, Guid? memberUserId, OpenConversationRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyList<ConversationResponse>> ListAsync(Guid actorUserId, Guid? memberUserId, CancellationToken cancellationToken);

    Task<ConversationResponse> FindAsync(Guid actorUserId, Guid? memberUserId, Guid conversationId, CancellationToken cancellationToken);

    Task<ConversationResponse> MarkReadAsync(Guid actorUserId, Guid? memberUserId, Guid conversationId, MarkReadRequest request, CancellationToken cancellationToken);

    Task<ConversationResponse> MarkDeliveredAsync(Guid actorUserId, Guid? memberUserId, Guid conversationId, MarkDeliveredRequest request, CancellationToken cancellationToken);

    Task<ConversationResponse> UpdatePreferencesAsync(Guid actorUserId, Guid? memberUserId, Guid conversationId, ConversationPreferenceRequest request, CancellationToken cancellationToken);

    Task<ConversationResponse> CloseAsync(Guid actorUserId, Guid? memberUserId, Guid conversationId, CloseConversationRequest request, CancellationToken cancellationToken);

    Task<ChatReportResponse> ReportAsync(Guid actorUserId, Guid? memberUserId, Guid conversationId, ReportConversationRequest request, CancellationToken cancellationToken);

    Task<ChatStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken);
}
