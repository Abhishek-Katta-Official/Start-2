using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Repositories;

namespace Matrimony.Profile.Tests;

public sealed class FakeProfileOutboxRepository : IProfileOutboxRepository
{
    public List<ProfileOutboxMessage> Added { get; } = [];

    public ProfileOutboxMessage Add(ProfileOutboxMessage message)
    {
        Added.Add(message);
        return message;
    }

    public Task<IReadOnlyList<ProfileOutboxMessage>> ListPendingAsync(int take, CancellationToken cancellationToken) => throw new NotSupportedException();
}
