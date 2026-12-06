namespace Matrimony.Subscription.Domain.Repositories;

public interface ISubscriptionNumberSequence
{
    Task<string> NextAsync(CancellationToken cancellationToken);
}
