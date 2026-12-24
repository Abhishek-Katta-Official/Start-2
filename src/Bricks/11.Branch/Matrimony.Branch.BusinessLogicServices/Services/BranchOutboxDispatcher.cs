using Matrimony.Branch.Domain.Entities;
using Matrimony.Branch.Domain.Repositories;
using Matrimony.SharedKernel.Branches;
using Matrimony.SharedKernel.Outbox;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Branch.BusinessLogicServices.Services;

public sealed class BranchOutboxDispatcher(IBranchOutboxRepository outbox, IBranchUnitOfWork unitOfWork, IEnumerable<IBranchEventSubscriber> subscribers, TimeProvider timeProvider)
{
    public const string JobName = "branch.outbox-dispatch";
    public const int BatchSize = 100;

    public static Task DispatchPendingAsync(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<IOutboxDrainer>().DrainAsync(JobName, BatchSize, services.GetRequiredService<BranchOutboxDispatcher>().DispatchAsync, cancellationToken);

    public async Task<int> DispatchAsync(CancellationToken cancellationToken)
    {
        var pending = await outbox.ListPendingAsync(BatchSize, cancellationToken);
        foreach (var message in pending) await PublishAsync(message, cancellationToken);
        await unitOfWork.TrySaveChangesAsync(cancellationToken);
        return pending.Count;
    }

    private async Task PublishAsync(BranchOutboxMessage message, CancellationToken cancellationToken)
    {
        try
        {
            await subscribers.HandleInTurnAsync(subscriber => subscriber.HandleAsync(ToEnvelope(message), cancellationToken));
            message.MarkPublished(timeProvider.GetUtcNow());
        }
        catch (Exception exception)
        {
            message.MarkFailed(exception.Message);
        }
    }

    private static BranchEventEnvelope ToEnvelope(BranchOutboxMessage message) =>
        new(message.Id, message.EventType, message.TenantId, message.BranchId, message.MemberUserId, message.ActorUserId, message.SubjectId, message.OccurredOn);
}
