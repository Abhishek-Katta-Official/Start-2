using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Tenancy;

namespace Matrimony.Api.Security;

public sealed class HttpTenantContext(IHttpContextAccessor accessor, IServiceProvider services) : ITenantContext
{
    public static readonly object ItemKey = typeof(TenantResolution);

    public Guid? TenantId => ReadResolution()?.ContextTenantId;

    private TenantResolution? ReadResolution() =>
        accessor.HttpContext is { } context && ReferenceEquals(context.RequestServices, services)
            ? context.Items[ItemKey] as TenantResolution
            : null;
}
