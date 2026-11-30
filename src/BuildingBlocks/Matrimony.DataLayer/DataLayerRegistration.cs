using Matrimony.SharedKernel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Matrimony.DataLayer;

public static class DataLayerRegistration
{
    public static IServiceCollection AddBrickDbContext<TContext>(
        this IServiceCollection services,
        IConfiguration configuration,
        string schema)
        where TContext : MatrimonyDbContext
    {
        services.TryAddSingleton(TimeProvider.System);
        services.TryAddScoped<ITenantContext, PlatformTenantContext>();
        services.TryAddScoped<IUserContext, SystemUserContext>();
        services.TryAddScoped<AuditingInterceptor>();

        var registry = FindRegistry(services);
        registry.Register(typeof(TContext));

        var connectionString = ResolveConnectionString(configuration);

        services.AddDbContext<TContext>((serviceProvider, options) => options
            .UseBrickSqlServer<TContext>(connectionString, schema)
            .AddInterceptors(serviceProvider.GetRequiredService<AuditingInterceptor>()));

        return services;
    }

    public static string ResolveConnectionString(IConfiguration? configuration) =>
        configuration?.GetConnectionString(DatabaseConnection.ConnectionStringName)
        ?? Environment.GetEnvironmentVariable(DatabaseConnection.EnvironmentVariableName)
        ?? DatabaseConnection.LocalDefault;

    private static DbContextRegistry FindRegistry(IServiceCollection services)
    {
        var existing = services.FirstOrDefault(descriptor => descriptor.ServiceType == typeof(DbContextRegistry));

        if (existing?.ImplementationInstance is DbContextRegistry registry)
        {
            return registry;
        }

        var created = new DbContextRegistry();
        services.AddSingleton(created);
        return created;
    }
}
