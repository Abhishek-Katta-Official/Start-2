using Matrimony.SharedKernel.Activity;

namespace Matrimony.Search.Tests.Fakes;

public sealed class FakeMemberActivityReader(IReadOnlyDictionary<Guid, DateTimeOffset> lastActive, int pageSize = int.MaxValue) : IMemberActivityReader
{
    public DateTimeOffset? AskedSince => AskedSinces.Count == 0 ? null : AskedSinces[0];

    public List<DateTimeOffset> AskedSinces { get; } = [];

    public Task<IReadOnlyDictionary<Guid, DateTimeOffset>> ListLastActiveAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyDictionary<Guid, DateTimeOffset>>(lastActive.Where(pair => userIds.Contains(pair.Key)).ToDictionary());

    public Task<IReadOnlyList<Guid>> ListActiveSinceAsync(DateTimeOffset since, CancellationToken cancellationToken)
    {
        AskedSinces.Add(since);
        return Task.FromResult<IReadOnlyList<Guid>>(lastActive.Where(pair => pair.Value >= since).OrderBy(pair => pair.Value).Take(pageSize).Select(pair => pair.Key).ToList());
    }
}
