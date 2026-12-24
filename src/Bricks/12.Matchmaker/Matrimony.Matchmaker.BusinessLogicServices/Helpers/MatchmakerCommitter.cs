using Matrimony.Integrations.Abstractions.Jobs;
using Matrimony.Matchmaker.BusinessLogicServices.Services;
using Matrimony.Matchmaker.Domain.Repositories;
using Matrimony.Matchmaker.Domain.Rules;

namespace Matrimony.Matchmaker.BusinessLogicServices.Helpers;

public sealed class MatchmakerCommitter(IMatchmakerUnitOfWork unitOfWork, IBackgroundJobScheduler scheduler)
{
    public const int MaximumAttempts = 3;

    public async Task RunAsync(Func<Task> change, CancellationToken cancellationToken)
    {
        for (var attempt = 1; attempt <= MaximumAttempts; attempt++)
        {
            if (await TryRunAsync(change, cancellationToken)) return;
        }
        throw MatchmakerErrors.Conflict();
    }

    public async Task<bool> TryRunAsync(Func<Task> change, CancellationToken cancellationToken)
    {
        unitOfWork.Reset();
        await change();
        var outboxCount = await unitOfWork.TrySaveChangesAsync(cancellationToken);
        if (outboxCount > 0) await scheduler.EnqueueAsync(MatchmakerOutboxDispatcher.JobName, MatchmakerOutboxDispatcher.DispatchPendingAsync, cancellationToken);
        return outboxCount is not null;
    }
}
