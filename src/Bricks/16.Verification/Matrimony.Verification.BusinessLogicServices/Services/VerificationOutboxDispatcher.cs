using Matrimony.SharedKernel.Outbox;
using Matrimony.SharedKernel.Verification;
using Matrimony.Verification.Domain.Entities;
using Matrimony.Verification.Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Verification.BusinessLogicServices.Services;

public sealed class VerificationOutboxDispatcher(IVerificationOutboxRepository outbox, IVerificationUnitOfWork unitOfWork, IEnumerable<IVerificationEventSubscriber> subscribers, TimeProvider timeProvider)
{
    public const string JobName = "verification.outbox-dispatch";

    public const int BatchSize = 100;

    public static Task DispatchPendingAsync(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<IOutboxDrainer>().DrainAsync(JobName, BatchSize, services.GetRequiredService<VerificationOutboxDispatcher>().DispatchAsync, cancellationToken);

    public async Task<int> DispatchAsync(CancellationToken cancellationToken)
    {
        var pending = await outbox.ListPendingAsync(BatchSize, cancellationToken);
        foreach (var message in pending) await PublishAsync(message, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return pending.Count;
    }

    private async Task PublishAsync(VerificationOutboxMessage message, CancellationToken cancellationToken)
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

    private static VerificationEventEnvelope ToEnvelope(VerificationOutboxMessage message) =>
        new(message.Id, message.EventType, message.EventVersion, message.VerificationCaseId, message.MemberUserId, message.TypeCode, message.OccurredOn);
}
