using Matrimony.Chat.Domain.Entities;
using Matrimony.Chat.Domain.Repositories;

namespace Matrimony.Chat.Tests;

public sealed class FakeChatOutbox : IChatOutboxRepository, IChatUnitOfWork
{
    public List<ChatOutboxMessage> Messages { get; } = [];

    public void Add(ChatOutboxMessage message) => Messages.Add(message);

    public Task<IReadOnlyList<ChatOutboxMessage>> ListPendingAsync(int take, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<ChatOutboxMessage>>(Messages.Where(message => message.PublishedOn is null).Take(take).ToList());

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken) => Task.FromResult(Messages.Count);
}
