using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Tenancy;

namespace Matrimony.Api.Security;

public sealed class TenantResolutionMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, ITenantContextResolver resolver)
    {
        var resolution = await ResolveAsync(context, resolver);
        context.Items[HttpTenantContext.ItemKey] = resolution;
        if (resolution.IsRefused) throw new BusinessRuleException(resolution.DenialCode!, "You can't work in this bureau (tenant) right now.");
        await next(context);
    }

    private static Task<TenantResolution> ResolveAsync(HttpContext context, ITenantContextResolver resolver) =>
        context.User.Identity?.IsAuthenticated == true && Guid.TryParse(context.User.FindFirst(ClaimsPrincipalReader.UserIdClaim)?.Value, out var userId)
            ? resolver.ResolveAsync(userId, context.User.IsStaff(), ReadRequestedTenant(context), context.RequestAborted)
            : Task.FromResult(TenantResolution.Platform);

    private static Guid? ReadRequestedTenant(HttpContext context) =>
        Guid.TryParse(context.Request.Headers[TenantHeaders.TenantId].ToString(), out var tenantId) ? tenantId : null;
}
