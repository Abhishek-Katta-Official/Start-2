namespace Matrimony.SharedKernel.Chat;

public interface IChatEventSubscriber
{
    Task HandleAsync(ChatEventEnvelope chatEvent, CancellationToken cancellationToken);
}
