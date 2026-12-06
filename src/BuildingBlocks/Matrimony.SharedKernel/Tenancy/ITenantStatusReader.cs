namespace Matrimony.SharedKernel.Tenancy;

public interface ITenantStatusReader
{
    Task<IReadOnlyList<Guid>> ListOperationalTenantIdsAsync(IReadOnlyCollection<Guid> tenantIds, CancellationToken cancellationToken);
}
