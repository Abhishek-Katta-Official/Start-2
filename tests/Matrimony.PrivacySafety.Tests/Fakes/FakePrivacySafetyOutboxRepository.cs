using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Repositories;

namespace Matrimony.PrivacySafety.Tests.Fakes;

public sealed class FakePrivacySafetyOutboxRepository : IPrivacySafetyOutboxRepository
{
    public List<PrivacySafetyOutboxMessage> Messages { get; } = [];

    public void Add(PrivacySafetyOutboxMessage message) => Messages.Add(message);

    public Task<IReadOnlyList<PrivacySafetyOutboxMessage>> ListPendingAsync(int take, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<PrivacySafetyOutboxMessage>>(Messages.Where(message => message.PublishedOn is null).Take(take).ToList());
}
