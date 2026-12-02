namespace Matrimony.SharedKernel.Preferences;

public interface IPreferenceEventSubscriber
{
    Task HandleAsync(PreferenceEventEnvelope preferenceEvent, CancellationToken cancellationToken);
}
