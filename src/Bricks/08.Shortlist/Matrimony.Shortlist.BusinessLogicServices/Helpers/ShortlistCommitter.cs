using Matrimony.Integrations.Abstractions.Jobs;
using Matrimony.Shortlist.BusinessLogicServices.Services;
using Matrimony.Shortlist.Domain.Repositories;

namespace Matrimony.Shortlist.BusinessLogicServices.Helpers;

public sealed class ShortlistCommitter(IShortlistUnitOfWork unitOfWork, IBackgroundJobScheduler scheduler)
{
    public async Task CommitAsync(CancellationToken cancellationToken)
    {
        if (await unitOfWork.SaveChangesAsync(cancellationToken)) await scheduler.EnqueueAsync(ShortlistOutboxDispatcher.JobName, ShortlistOutboxDispatcher.DispatchPendingAsync, cancellationToken);
    }

    public async Task<TResult> CommitAsync<TResult>(Func<TResult> readResult, CancellationToken cancellationToken)
    {
        await CommitAsync(cancellationToken);
        return readResult();
    }
}
