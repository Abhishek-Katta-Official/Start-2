using Matrimony.SharedKernel.Interests;

namespace Matrimony.Search.Tests.Fakes;

public sealed class FakeInterestHistoryReader(params Guid[] contacted) : IInterestHistoryReader
{
    public int CallCount { get; private set; }

    public Task<IReadOnlyList<InterestContact>> ListContactsAsync(Guid memberUserId, CancellationToken cancellationToken)
    {
        CallCount += 1;
        return Task.FromResult<IReadOnlyList<InterestContact>>(contacted.Select(userId => new InterestContact(userId, InterestStandings.Sent)).ToList());
    }
}
