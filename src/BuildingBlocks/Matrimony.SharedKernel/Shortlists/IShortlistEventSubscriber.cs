namespace Matrimony.SharedKernel.Shortlists;

public interface IShortlistEventSubscriber
{
    Task HandleAsync(ShortlistEventEnvelope shortlistEvent, CancellationToken cancellationToken);
}
