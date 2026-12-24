using Matrimony.Matchmaker.Domain.Entities;
using Matrimony.Matchmaker.Domain.Repositories;
using Matrimony.SharedKernel.Matchmaking;
using Matrimony.SharedKernel.Outbox;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Matchmaker.BusinessLogicServices.Services;

public sealed class MatchmakerOutboxDispatcher(IMatchmakerOutboxRepository outbox, IMatchmakerUnitOfWork unitOfWork, IEnumerable<IMatchmakerEventSubscriber> subscribers, TimeProvider timeProvider)
{
    public const string JobName = "matchmaker.outbox-dispatch";
    public const int BatchSize = 100;

    public static Task DispatchPendingAsync(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<IOutboxDrainer>().DrainAsync(JobName, BatchSize, services.GetRequiredService<MatchmakerOutboxDispatcher>().DispatchAsync, cancellationToken);

    public async Task<int> DispatchAsync(CancellationToken cancellationToken)
    {
        var pending = await outbox.ListPendingAsync(BatchSize, cancellationToken);
        foreach (var message in pending) await PublishAsync(message, cancellationToken);
        await unitOfWork.TrySaveChangesAsync(cancellationToken);
        return pending.Count;
    }

    private async Task PublishAsync(MatchmakerOutboxMessage message, CancellationToken cancellationToken)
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

    private static MatchmakerEventEnvelope ToEnvelope(MatchmakerOutboxMessage message) =>
        new(message.Id, message.EventType, message.MemberUserId, message.MatchmakerUserId, message.MatchmakerId, message.ActorUserId, message.SubjectId, message.OccurredOn);
}
