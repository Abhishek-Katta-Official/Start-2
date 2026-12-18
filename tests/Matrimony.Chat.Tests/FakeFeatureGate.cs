using Matrimony.SharedKernel;

namespace Matrimony.Chat.Tests;

public sealed class FakeFeatureGate : IFeatureGate
{
    public Task<bool> IsEnabledAsync(Guid userId, string featureCode, CancellationToken cancellationToken) => Task.FromResult(true);
}
