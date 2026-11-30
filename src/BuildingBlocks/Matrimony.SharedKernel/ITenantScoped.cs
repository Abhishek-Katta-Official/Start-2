namespace Matrimony.SharedKernel;

public interface ITenantScoped
{
    Guid TenantId { get; }
}
