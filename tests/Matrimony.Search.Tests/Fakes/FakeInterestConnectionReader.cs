using Matrimony.SharedKernel.Interests;

namespace Matrimony.Search.Tests.Fakes;

public sealed class FakeInterestConnectionReader(params Guid[] connected) : IInterestConnectionReader
{
    public int Calls { get; private set; }

    public Task<bool> AreConnectedAsync(Guid memberUserId, Guid otherMemberUserId, CancellationToken cancellationToken)
    {
        Calls++;
        return Task.FromResult(connected.Contains(otherMemberUserId));
    }

    public Task<IReadOnlyList<Guid>> ListConnectedAmongAsync(Guid memberUserId, IReadOnlyCollection<Guid> otherMemberUserIds, CancellationToken cancellationToken)
    {
        Calls++;
        return Task.FromResult<IReadOnlyList<Guid>>(otherMemberUserIds.Where(connected.Contains).ToList());
    }
}
