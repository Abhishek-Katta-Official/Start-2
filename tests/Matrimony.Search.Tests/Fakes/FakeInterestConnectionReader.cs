using Matrimony.SharedKernel.Interests;

namespace Matrimony.Search.Tests.Fakes;

public sealed class FakeInterestConnectionReader(params Guid[] connected) : IInterestConnectionReader
{
    public Task<bool> AreConnectedAsync(Guid memberUserId, Guid otherMemberUserId, CancellationToken cancellationToken) =>
        Task.FromResult(connected.Contains(otherMemberUserId));
}
