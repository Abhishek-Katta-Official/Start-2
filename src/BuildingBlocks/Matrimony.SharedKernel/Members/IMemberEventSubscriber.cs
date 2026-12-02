namespace Matrimony.SharedKernel.Members;

public interface IMemberEventSubscriber
{
    Task HandleAsync(MemberEventEnvelope memberEvent, CancellationToken cancellationToken);
}
