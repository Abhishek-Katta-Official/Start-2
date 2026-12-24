using Matrimony.Chat.Domain.Entities;
using Matrimony.Chat.Domain.Repositories;

namespace Matrimony.Chat.Tests;

public sealed class FakeChatMessageRepository(ChatMessage message) : IChatMessageRepository
{
    public void Add(ChatMessage added) { }

    public Task<ChatMessage?> FindAsync(Guid messageId, CancellationToken cancellationToken) => Task.FromResult<ChatMessage?>(message);

    public Task<ChatMessage?> FindByClientIdAsync(Guid conversationId, Guid senderUserId, string clientMessageId, CancellationToken cancellationToken) => Task.FromResult<ChatMessage?>(null);

    public Task<IReadOnlyList<ChatMessage>> ListBeforeAsync(Guid conversationId, long? beforeSequence, int take, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<ChatMessage>>([message]);

    public Task<IReadOnlyList<ChatMessage>> ListAfterAsync(Guid conversationId, long afterSequence, int take, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<ChatMessage>>([]);

    public Task<int> CountAsync(CancellationToken cancellationToken) => Task.FromResult(1);
}
