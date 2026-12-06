namespace Matrimony.Tenant.Domain.Repositories;

public interface ITenantUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
