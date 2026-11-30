using System.Collections.Concurrent;
using Matrimony.Chat.Domain.Entities;
using Matrimony.Chat.Domain.Repositories;

namespace Matrimony.Chat.Infrastructure.Repositories;

public sealed class InMemoryChatMessageRepository : IChatMessageRepository
{
    private readonly ConcurrentDictionary<Guid, ChatMessage> _entities = new();

    public Task AddAsync(ChatMessage entity, CancellationToken cancellationToken)
    {
        _entities[entity.Id] = entity;
        return Task.CompletedTask;
    }

    public Task<ChatMessage?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult(_entities.GetValueOrDefault(id));

    public Task<IReadOnlyList<ChatMessage>> ListAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<ChatMessage>>(_entities.Values.ToList());
}
