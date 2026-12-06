using Matrimony.Integrations.Abstractions.Jobs;
using Matrimony.Subscription.BusinessLogicServices.Services;
using Matrimony.Subscription.Domain.Repositories;

namespace Matrimony.Subscription.BusinessLogicServices.Helpers;

public sealed class SubscriptionCommitter(ISubscriptionUnitOfWork unitOfWork, IBackgroundJobScheduler scheduler)
{
    public async Task CommitAsync(CancellationToken cancellationToken)
    {
        if (await unitOfWork.SaveChangesAsync(cancellationToken) > 0) await scheduler.EnqueueAsync(SubscriptionOutboxDispatcher.JobName, SubscriptionOutboxDispatcher.DispatchPendingAsync, cancellationToken);
    }
}
