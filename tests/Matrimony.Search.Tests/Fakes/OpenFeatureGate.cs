using Matrimony.SharedKernel;

namespace Matrimony.Search.Tests.Fakes;

public sealed class OpenFeatureGate : IFeatureGate
{
    public Task<bool> IsEnabledAsync(Guid userId, string featureCode, CancellationToken cancellationToken) => Task.FromResult(true);
}
