namespace Matrimony.SharedKernel.Subscriptions;

public interface IEntitlementReader
{
    Task<EntitlementDecision> EvaluateAsync(Guid userId, string featureCode, CancellationToken cancellationToken);

    Task<IReadOnlyList<EntitlementDecision>> ListAsync(Guid userId, CancellationToken cancellationToken);
}
