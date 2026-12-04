using Matrimony.Integrations.Abstractions.Jobs;
using Matrimony.Interest.BusinessLogicServices.Services;
using Matrimony.Interest.Domain.Repositories;

namespace Matrimony.Interest.BusinessLogicServices.Helpers;

public sealed class InterestCommitter(IInterestUnitOfWork unitOfWork, IBackgroundJobScheduler scheduler)
{
    public async Task CommitAsync(CancellationToken cancellationToken)
    {
        if (await unitOfWork.SaveChangesAsync(cancellationToken)) await scheduler.EnqueueAsync(InterestOutboxDispatcher.JobName, InterestOutboxDispatcher.DispatchPendingAsync, cancellationToken);
    }
}
