namespace Matrimony.SharedKernel.Interests;

public interface IInterestEventSubscriber
{
    Task HandleAsync(InterestEventEnvelope interestEvent, CancellationToken cancellationToken);
}
