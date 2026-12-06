using Matrimony.Chat.BusinessLogicServices.Services;
using Matrimony.Chat.Domain.Repositories;
using Matrimony.Integrations.Abstractions.Jobs;

namespace Matrimony.Chat.BusinessLogicServices.Helpers;

public sealed class ChatCommitter(IChatUnitOfWork unitOfWork, IBackgroundJobScheduler scheduler)
{
    public async Task CommitAsync(CancellationToken cancellationToken)
    {
        if (await unitOfWork.SaveChangesAsync(cancellationToken) > 0) await scheduler.EnqueueAsync(ChatOutboxDispatcher.JobName, ChatOutboxDispatcher.DispatchPendingAsync, cancellationToken);
    }
}
