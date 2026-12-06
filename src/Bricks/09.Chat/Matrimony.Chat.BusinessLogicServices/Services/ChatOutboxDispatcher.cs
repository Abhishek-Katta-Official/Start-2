using Matrimony.Chat.Domain.Entities;
using Matrimony.Chat.Domain.Repositories;
using Matrimony.SharedKernel.Chat;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Chat.BusinessLogicServices.Services;

public sealed class ChatOutboxDispatcher(IChatOutboxRepository outbox, IChatUnitOfWork unitOfWork, IEnumerable<IChatEventSubscriber> subscribers, TimeProvider timeProvider)
{
    public const string JobName = "chat.outbox-dispatch";

    public const int BatchSize = 200;

    public static Task DispatchPendingAsync(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<ChatOutboxDispatcher>().DispatchAsync(cancellationToken);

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

    private async Task PublishAsync(ChatOutboxMessage message, CancellationToken cancellationToken)
    {
        try
        {
            foreach (var subscriber in subscribers) await subscriber.HandleAsync(ToEnvelope(message), cancellationToken);
            message.MarkPublished(timeProvider.GetUtcNow());
        }
        catch (Exception exception)
        {
            message.MarkFailed(exception.Message);
        }
    }

    private static ChatEventEnvelope ToEnvelope(ChatOutboxMessage message) =>
        new(message.Id, message.EventType, message.ConversationId, message.SenderMemberUserId, message.RecipientMemberUserId, message.OccurredOn);
}
