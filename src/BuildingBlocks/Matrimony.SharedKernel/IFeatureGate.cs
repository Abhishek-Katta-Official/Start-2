namespace Matrimony.SharedKernel;

public interface IFeatureGate
{
    Task<bool> IsEnabledAsync(Guid userId, string featureCode, CancellationToken cancellationToken);
}
