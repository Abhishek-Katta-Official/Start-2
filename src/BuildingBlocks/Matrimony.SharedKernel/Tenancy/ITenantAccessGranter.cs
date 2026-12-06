namespace Matrimony.SharedKernel.Tenancy;

public interface ITenantAccessGranter
{
    Task GrantTenantOwnerAsync(Guid userId, Guid tenantId, Guid? grantedByUserId, CancellationToken cancellationToken);
}
