using Matrimony.Chat.Domain.Entities;

namespace Matrimony.Chat.Domain.Repositories;

public interface IChatOutboxRepository
{
    void Add(ChatOutboxMessage message);

    Task<IReadOnlyList<ChatOutboxMessage>> ListPendingAsync(int take, CancellationToken cancellationToken);
}
