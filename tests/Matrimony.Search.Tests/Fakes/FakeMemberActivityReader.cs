using Matrimony.SharedKernel.Activity;

namespace Matrimony.Search.Tests.Fakes;

public sealed class FakeMemberActivityReader(IReadOnlyDictionary<Guid, DateTimeOffset> lastActive) : IMemberActivityReader
{
    public DateTimeOffset? AskedSince { get; private set; }

    public Task<IReadOnlyDictionary<Guid, DateTimeOffset>> ListLastActiveAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyDictionary<Guid, DateTimeOffset>>(lastActive.Where(pair => userIds.Contains(pair.Key)).ToDictionary());

    public Task<IReadOnlyList<Guid>> ListActiveSinceAsync(DateTimeOffset since, CancellationToken cancellationToken)
    {
        AskedSince = since;
        return Task.FromResult<IReadOnlyList<Guid>>(lastActive.Where(pair => pair.Value >= since).Select(pair => pair.Key).ToList());
    }
}
