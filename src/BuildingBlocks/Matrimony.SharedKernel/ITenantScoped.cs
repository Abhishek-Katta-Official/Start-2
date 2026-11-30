namespace Matrimony.SharedKernel;

/// <summary>
/// Marks an entity that belongs to a single bureau tenant (cross-cutting tenant isolation).
/// </summary>
public interface ITenantScoped
{
    Guid TenantId { get; }
}
