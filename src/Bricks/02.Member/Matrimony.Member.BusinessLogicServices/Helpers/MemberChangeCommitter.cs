using Matrimony.Integrations.Abstractions.Jobs;
using Matrimony.Member.BusinessLogicServices.Services;
using Matrimony.Member.Domain.Repositories;

namespace Matrimony.Member.BusinessLogicServices.Helpers;

public sealed class MemberChangeCommitter(IMemberUnitOfWork unitOfWork, IBackgroundJobScheduler scheduler)
{
    public async Task CommitAsync(CancellationToken cancellationToken)
    {
        var outboxCount = await unitOfWork.SaveChangesAsync(cancellationToken);
        if (outboxCount > 0) await scheduler.EnqueueAsync(MemberOutboxDispatcher.JobName, MemberOutboxDispatcher.DispatchPendingAsync, cancellationToken);
    }

    public async Task<T> CommitAsync<T>(T result, CancellationToken cancellationToken)
    {
        await CommitAsync(cancellationToken);
        return result;
    }
}
