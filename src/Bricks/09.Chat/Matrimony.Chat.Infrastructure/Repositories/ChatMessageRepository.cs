using Matrimony.Chat.Domain.Entities;
using Matrimony.Chat.Domain.Repositories;
using Matrimony.Chat.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Chat.Infrastructure.Repositories;

public sealed class ChatMessageRepository(ChatDbContext context) : IChatMessageRepository
{
    public void Add(ChatMessage message) => context.ChatMessages.Add(message);

    public Task<ChatMessage?> FindAsync(Guid messageId, CancellationToken cancellationToken) =>
        context.ChatMessages.FirstOrDefaultAsync(message => message.Id == messageId, cancellationToken);

    public Task<ChatMessage?> FindByClientIdAsync(Guid conversationId, Guid senderUserId, string clientMessageId, CancellationToken cancellationToken) =>
        context.ChatMessages.FirstOrDefaultAsync(message => message.ConversationId == conversationId && message.SenderUserId == senderUserId && message.ClientMessageId == clientMessageId, cancellationToken);

    public async Task<IReadOnlyList<ChatMessage>> ListBeforeAsync(Guid conversationId, long? beforeSequence, int take, CancellationToken cancellationToken) =>
        (await context.ChatMessages.AsNoTracking()
            .Where(message => message.ConversationId == conversationId && (beforeSequence == null || message.Sequence < beforeSequence))
            .OrderByDescending(message => message.Sequence)
            .Take(take)
            .ToListAsync(cancellationToken))
        .OrderBy(message => message.Sequence)
        .ToList();

    public async Task<IReadOnlyList<ChatMessage>> ListAfterAsync(Guid conversationId, long afterSequence, int take, CancellationToken cancellationToken) =>
        await context.ChatMessages.AsNoTracking()
            .Where(message => message.ConversationId == conversationId && message.Sequence > afterSequence)
            .OrderBy(message => message.Sequence)
            .Take(take)
            .ToListAsync(cancellationToken);

    public Task<int> CountAsync(CancellationToken cancellationToken) => context.ChatMessages.CountAsync(cancellationToken);
}
