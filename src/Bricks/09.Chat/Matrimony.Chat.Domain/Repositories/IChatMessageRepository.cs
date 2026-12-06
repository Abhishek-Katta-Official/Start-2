using Matrimony.Chat.Domain.Entities;

namespace Matrimony.Chat.Domain.Repositories;

public interface IChatMessageRepository
{
    void Add(ChatMessage message);

    Task<ChatMessage?> FindAsync(Guid messageId, CancellationToken cancellationToken);

    Task<ChatMessage?> FindByClientIdAsync(Guid conversationId, Guid senderUserId, string clientMessageId, CancellationToken cancellationToken);

    Task<IReadOnlyList<ChatMessage>> ListBeforeAsync(Guid conversationId, long? beforeSequence, int take, CancellationToken cancellationToken);

    Task<IReadOnlyList<ChatMessage>> ListAfterAsync(Guid conversationId, long afterSequence, int take, CancellationToken cancellationToken);

    Task<int> CountAsync(CancellationToken cancellationToken);
}
