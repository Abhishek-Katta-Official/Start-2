using Matrimony.Integrations.Abstractions.Jobs;
using Matrimony.PrivacySafety.BusinessLogicServices.Services;
using Matrimony.PrivacySafety.Domain.Repositories;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Helpers;

public sealed class PrivacySafetyCommitter(IPrivacySafetyUnitOfWork unitOfWork, IBackgroundJobScheduler scheduler)
{
    public async Task CommitAsync(CancellationToken cancellationToken)
    {
        if (await unitOfWork.SaveChangesAsync(cancellationToken) > 0) await scheduler.EnqueueAsync(PrivacySafetyOutboxDispatcher.JobName, PrivacySafetyOutboxDispatcher.DispatchPendingAsync, cancellationToken);
    }
}
