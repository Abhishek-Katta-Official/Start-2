using Matrimony.Chat.Domain.Entities;
using Matrimony.Chat.Domain.Repositories;
using Matrimony.Chat.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Chat.Infrastructure.Repositories;

public sealed class ChatMessageRepository(ChatDbContext context) : IChatMessageRepository
{
    public async Task AddAsync(ChatMessage entity, CancellationToken cancellationToken)
    {
        context.ChatMessages.Add(entity);
        await context.SaveChangesAsync(cancellationToken);
    }

    public Task<ChatMessage?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.ChatMessages.FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);

    public async Task<IReadOnlyList<ChatMessage>> ListAsync(CancellationToken cancellationToken) =>
        await context.ChatMessages
            .AsNoTracking()
            .OrderBy(entity => entity.CreatedOn)
            .ToListAsync(cancellationToken);
}
