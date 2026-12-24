using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Repositories;
using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel.Outbox;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Member.BusinessLogicServices.Services;

public sealed class MemberOutboxDispatcher(IMemberOutboxRepository outbox, IMemberUnitOfWork unitOfWork, IEnumerable<IMemberEventSubscriber> subscribers, TimeProvider timeProvider)
{
    public const string JobName = "member.outbox-dispatch";

    public const int BatchSize = 100;

    public static Task DispatchPendingAsync(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<IOutboxDrainer>().DrainAsync(JobName, BatchSize, services.GetRequiredService<MemberOutboxDispatcher>().DispatchAsync, cancellationToken);

    public async Task<int> DispatchAsync(CancellationToken cancellationToken)
    {
        var pending = await outbox.ListPendingAsync(BatchSize, cancellationToken);
        foreach (var message in pending)
        {
            await PublishAsync(message, cancellationToken);
        }
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return pending.Count;
    }

    private async Task PublishAsync(MemberOutboxMessage message, CancellationToken cancellationToken)
    {
        try
        {
            await Task.WhenAll(subscribers.Select(subscriber => subscriber.HandleAsync(ToEnvelope(message), cancellationToken)));
            message.MarkPublished(timeProvider.GetUtcNow());
        }
        catch (Exception exception)
        {
            message.MarkFailed(exception.Message);
        }
    }

    private static MemberEventEnvelope ToEnvelope(MemberOutboxMessage message) =>
        new(message.Id, message.EventType, message.MemberId, message.MemberUserId, message.TargetUserId, message.Payload, message.OccurredOn);
}
