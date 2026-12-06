namespace Matrimony.SharedKernel.Tenancy;

public interface ITenantEventSubscriber
{
    Task HandleAsync(TenantEventEnvelope tenantEvent, CancellationToken cancellationToken);
}
