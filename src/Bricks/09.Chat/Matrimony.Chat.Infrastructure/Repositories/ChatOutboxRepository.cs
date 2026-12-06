using Matrimony.Chat.Domain.Entities;
using Matrimony.Chat.Domain.Repositories;
using Matrimony.Chat.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Chat.Infrastructure.Repositories;

public sealed class ChatOutboxRepository(ChatDbContext context) : IChatOutboxRepository
{
    public void Add(ChatOutboxMessage message) => context.ChatOutboxMessages.Add(message);

    public async Task<IReadOnlyList<ChatOutboxMessage>> ListPendingAsync(int take, CancellationToken cancellationToken) =>
        await context.ChatOutboxMessages
            .Where(message => message.PublishedOn == null && message.AttemptCount < ChatOutboxMessage.MaximumAttempts)
            .OrderBy(message => message.OccurredOn)
            .Take(take)
            .ToListAsync(cancellationToken);
}
