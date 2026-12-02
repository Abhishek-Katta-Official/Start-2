using Matrimony.Integrations.Abstractions.Jobs;
using Matrimony.Profile.BusinessLogicServices.Services;
using Matrimony.Profile.Domain.Repositories;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public sealed class ProfileChangeCommitter(IProfileUnitOfWork unitOfWork, IBackgroundJobScheduler scheduler)
{
    public async Task CommitAsync(CancellationToken cancellationToken)
    {
        if (await unitOfWork.SaveChangesAsync(cancellationToken)) await scheduler.EnqueueAsync(ProfileOutboxDispatcher.JobName, ProfileOutboxDispatcher.DispatchPendingAsync, cancellationToken);
    }
}
