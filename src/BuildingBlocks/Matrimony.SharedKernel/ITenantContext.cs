namespace Matrimony.SharedKernel;

public interface ITenantContext
{
    Guid? TenantId { get; }
}
