using Matrimony.Api.Errors;
using Matrimony.Api.Security;
using Matrimony.DataLayer.Health;
using Matrimony.Identity.Api;
using Matrimony.Integrations.Registration;
using Matrimony.Integrations.SignalR.Registration;
using Matrimony.SharedKernel;

namespace Matrimony.Api.Composition;

public static class PlatformServiceRegistration
{
    public static WebApplicationBuilder AddMatrimonyServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddPlatformServices(builder.Configuration).AddBricks(builder.Configuration);
        return builder;
    }

    private static IServiceCollection AddPlatformServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpContextAccessor().AddScoped<IUserContext, HttpUserContext>().AddScoped<ITenantContext, HttpTenantContext>();
        services.AddProblemDetails().AddExceptionHandler<ClientAbortExceptionHandler>().AddExceptionHandler<BusinessRuleExceptionHandler>();
        services.AddIdentityAuthentication(configuration).AddIntegrationSockets(configuration).AddRealtimeHub(configuration);
        services.AddControllers(ControllerConventions.Apply);
        services.AddEndpointsApiExplorer().AddMatrimonySwagger().AddPlatformHealthChecks(configuration);
        return services.AddPortalCors(configuration);
    }

    private static IServiceCollection AddPortalCors(this IServiceCollection services, IConfiguration configuration)
    {
        var portalOrigins = configuration.GetSection("Cors:PortalOrigins").Get<string[]>() ?? [];
        return services.AddCors(options => options.AddDefaultPolicy(policy => policy.WithOrigins(portalOrigins).AllowAnyHeader().AllowAnyMethod().AllowCredentials()));
    }
}
