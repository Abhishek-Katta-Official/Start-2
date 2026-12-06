namespace Matrimony.SharedKernel.Safety;

public interface IPrivacySafetyEventSubscriber
{
    Task HandleAsync(PrivacySafetyEventEnvelope safetyEvent, CancellationToken cancellationToken);
}
