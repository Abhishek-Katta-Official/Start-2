using Matrimony.Integrations.Abstractions.Jobs;
using Matrimony.Preferences.BusinessLogicServices.Services;
using Matrimony.Preferences.Domain.Repositories;

namespace Matrimony.Preferences.BusinessLogicServices.Helpers;

public sealed class PreferenceCommitter(IPreferenceUnitOfWork unitOfWork, IBackgroundJobScheduler scheduler)
{
    public async Task CommitAsync(CancellationToken cancellationToken)
    {
        if (await unitOfWork.SaveChangesAsync(cancellationToken)) await scheduler.EnqueueAsync(PreferenceOutboxDispatcher.JobName, PreferenceOutboxDispatcher.DispatchPendingAsync, cancellationToken);
    }
}
