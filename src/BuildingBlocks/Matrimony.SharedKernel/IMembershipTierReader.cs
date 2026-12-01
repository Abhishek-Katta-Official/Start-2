namespace Matrimony.SharedKernel;

public interface IMembershipTierReader
{
    Task<bool> HasPaidPlanAsync(Guid userId, CancellationToken cancellationToken);
}
