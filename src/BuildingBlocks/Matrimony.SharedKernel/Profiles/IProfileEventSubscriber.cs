namespace Matrimony.SharedKernel.Profiles;

public interface IProfileEventSubscriber
{
    Task HandleAsync(ProfileEventEnvelope profileEvent, CancellationToken cancellationToken);
}
