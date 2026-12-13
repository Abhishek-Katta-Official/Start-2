using Matrimony.SharedKernel.Members;

namespace Matrimony.Profile.Tests;

public sealed class FakeMemberPlacementReader(MemberPlacement placement) : IMemberPlacementReader
{
    public Task<MemberPlacement> ReadAsync(Guid memberUserId, CancellationToken cancellationToken) => Task.FromResult(placement);
}
