namespace Matrimony.SharedKernel.Directory;

public interface ITenantDirectory
{
    Task<bool> IsActiveTenantAsync(Guid tenantId, CancellationToken cancellationToken);
}
