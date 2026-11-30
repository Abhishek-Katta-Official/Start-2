using Matrimony.Chat.Domain.Entities;

namespace Matrimony.Chat.Domain.Repositories;

public interface IChatMessageRepository
{
    Task AddAsync(ChatMessage entity, CancellationToken cancellationToken);

    Task<ChatMessage?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<ChatMessage>> ListAsync(CancellationToken cancellationToken);
}
