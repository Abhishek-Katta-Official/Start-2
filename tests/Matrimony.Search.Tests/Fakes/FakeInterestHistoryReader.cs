using Matrimony.SharedKernel.Interests;

namespace Matrimony.Search.Tests.Fakes;

public sealed class FakeInterestHistoryReader(params Guid[] contacted) : IInterestHistoryReader
{
    public int CallCount { get; private set; }

    public Task<IReadOnlyList<Guid>> ListContactedCounterpartsAsync(Guid memberUserId, CancellationToken cancellationToken)
    {
        CallCount += 1;
        return Task.FromResult<IReadOnlyList<Guid>>(contacted);
    }
}
