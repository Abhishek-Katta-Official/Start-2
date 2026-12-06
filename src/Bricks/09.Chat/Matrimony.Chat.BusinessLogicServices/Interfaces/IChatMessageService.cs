using Matrimony.Chat.DTOs.Requests;
using Matrimony.Chat.DTOs.Responses;

namespace Matrimony.Chat.BusinessLogicServices.Interfaces;

public interface IChatMessageService
{
    Task<ChatMessagePageResponse> ListAsync(Guid actorUserId, Guid? memberUserId, Guid conversationId, long? before, long? after, int? limit, CancellationToken cancellationToken);

    Task<ChatMessageResponse> SendAsync(Guid actorUserId, Guid? memberUserId, Guid conversationId, SendMessageRequest request, CancellationToken cancellationToken);

    Task<ChatMessageResponse> EditAsync(Guid actorUserId, Guid? memberUserId, Guid messageId, EditMessageRequest request, CancellationToken cancellationToken);

    Task<ChatMessageResponse> DeleteAsync(Guid actorUserId, Guid? memberUserId, Guid messageId, CancellationToken cancellationToken);
}
