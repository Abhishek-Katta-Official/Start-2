using Matrimony.Branch.BusinessLogicServices.Services;
using Matrimony.Branch.Domain.Repositories;
using Matrimony.Branch.Domain.Rules;
using Matrimony.Integrations.Abstractions.Jobs;

namespace Matrimony.Branch.BusinessLogicServices.Helpers;

public sealed class BranchCommitter(IBranchUnitOfWork unitOfWork, IBackgroundJobScheduler scheduler)
{
    public const int MaximumAttempts = 3;

    public async Task RunAsync(Func<Task> change, CancellationToken cancellationToken)
    {
        for (var attempt = 1; attempt <= MaximumAttempts; attempt++)
        {
            if (await TryRunAsync(change, cancellationToken)) return;
        }
        throw BranchErrors.Conflict();
    }

    public async Task<bool> TryRunAsync(Func<Task> change, CancellationToken cancellationToken)
    {
        unitOfWork.Reset();
        await change();
        var outboxCount = await unitOfWork.TrySaveChangesAsync(cancellationToken);
        if (outboxCount > 0) await scheduler.EnqueueAsync(BranchOutboxDispatcher.JobName, BranchOutboxDispatcher.DispatchPendingAsync, cancellationToken);
        return outboxCount is not null;
    }
}
