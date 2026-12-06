namespace Matrimony.Api.Security;

public static class TenantResolutionExtensions
{
    public static IApplicationBuilder UseTenantResolution(this IApplicationBuilder app) => app.UseMiddleware<TenantResolutionMiddleware>();

    public static IApplicationBuilder UseRequestSecurity(this IApplicationBuilder app) =>
        app.UseAuthentication().UseTenantResolution().UseAuthorization();
}
