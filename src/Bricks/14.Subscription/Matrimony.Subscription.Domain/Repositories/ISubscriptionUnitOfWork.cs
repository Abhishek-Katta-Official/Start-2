namespace Matrimony.Subscription.Domain.Repositories;

public interface ISubscriptionUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
