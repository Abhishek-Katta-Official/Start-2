using Matrimony.Integrations.Abstractions.Jobs;
using Matrimony.Tenant.BusinessLogicServices.Services;
using Matrimony.Tenant.Domain.Repositories;

namespace Matrimony.Tenant.BusinessLogicServices.Helpers;

public sealed class TenantChangeCommitter(ITenantUnitOfWork unitOfWork, IBackgroundJobScheduler scheduler)
{
    public async Task CommitAsync(CancellationToken cancellationToken)
    {
        var outboxCount = await unitOfWork.SaveChangesAsync(cancellationToken);
        if (outboxCount > 0) await scheduler.EnqueueAsync(TenantOutboxDispatcher.JobName, TenantOutboxDispatcher.DispatchPendingAsync, cancellationToken);
    }
}
