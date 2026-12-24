using Matrimony.Integrations.Abstractions.Jobs;
using Matrimony.Verification.BusinessLogicServices.Services;
using Matrimony.Verification.Domain.Repositories;

namespace Matrimony.Verification.BusinessLogicServices.Helpers;

public sealed class VerificationCommitter(IVerificationUnitOfWork unitOfWork, IBackgroundJobScheduler scheduler)
{
    public async Task CommitAsync(CancellationToken cancellationToken)
    {
        if (await unitOfWork.SaveChangesAsync(cancellationToken) > 0) await scheduler.EnqueueAsync(VerificationOutboxDispatcher.JobName, VerificationOutboxDispatcher.DispatchPendingAsync, cancellationToken);
    }
}
