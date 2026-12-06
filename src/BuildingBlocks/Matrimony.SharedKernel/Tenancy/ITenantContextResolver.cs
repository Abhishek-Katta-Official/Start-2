namespace Matrimony.SharedKernel.Tenancy;

public interface ITenantContextResolver
{
    Task<TenantResolution> ResolveAsync(Guid userId, bool isStaff, Guid? requestedTenantId, CancellationToken cancellationToken);
}
