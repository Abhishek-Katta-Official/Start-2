namespace Matrimony.SharedKernel.Tenancy;

public sealed record TenantResolution(TenantScopeKind Kind, Guid? TenantId, string? DenialCode)
{
    public static readonly TenantResolution Platform = new(TenantScopeKind.Platform, null, null);

    public static readonly TenantResolution NoTenant = new(TenantScopeKind.Denied, null, null);

    public static TenantResolution For(Guid tenantId) => new(TenantScopeKind.Tenant, tenantId, null);

    public static TenantResolution Refused(string denialCode) => new(TenantScopeKind.Denied, null, denialCode);

    public bool IsRefused => DenialCode is not null;

    public Guid? ContextTenantId => Kind switch
    {
        TenantScopeKind.Platform => null,
        TenantScopeKind.Tenant => TenantId,
        _ => Guid.Empty
    };
}
