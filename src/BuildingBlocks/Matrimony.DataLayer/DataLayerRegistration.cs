using Matrimony.DataLayer.History;
using Matrimony.DataLayer.Outbox;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.History;
using Matrimony.SharedKernel.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Matrimony.DataLayer;

public static class DataLayerRegistration
{
    public static IServiceCollection AddBrickDbContext<TContext>(this IServiceCollection services, IConfiguration configuration, string schema)
        where TContext : MatrimonyDbContext
    {
        var connectionString = ResolveConnectionString(configuration);
        services.AddOutboxDrainer(connectionString).AddDataLayerDefaults().ReadContextRegistry().Register(typeof(TContext));
        return services.AddDbContext<TContext>((provider, options) => options
            .UseBrickSqlServer<TContext>(connectionString, schema)
            .AddInterceptors(provider.GetRequiredService<AuditingInterceptor>(), provider.GetRequiredService<FieldChangeInterceptor>()));
    }

    public static string ResolveConnectionString(IConfiguration? configuration) =>
        configuration?.GetConnectionString(DatabaseConnection.ConnectionStringName)
        ?? Environment.GetEnvironmentVariable(DatabaseConnection.EnvironmentVariableName)
        ?? DatabaseConnection.LocalDefault;

    private static IServiceCollection AddOutboxDrainer(this IServiceCollection services, string connectionString)
    {
        services.TryAddSingleton<IApplicationLock>(new SqlApplicationLock(connectionString));
        services.TryAddSingleton<IOutboxDrainer, OutboxDrainer>();
        return services;
    }

    private static IServiceCollection AddDataLayerDefaults(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.TryAddScoped<ITenantContext, PlatformTenantContext>();
        services.TryAddScoped<IUserContext, SystemUserContext>();
        services.TryAddScoped<AuditingInterceptor>();
        return services.AddFieldChangeHistory();
    }

    private static IServiceCollection AddFieldChangeHistory(this IServiceCollection services)
    {
        services.TryAddScoped<FieldChangeInterceptor>();
        services.TryAddScoped<IFieldChangeReverter, FieldChangeReverter>();
        return services;
    }

    private static DbContextRegistry ReadContextRegistry(this IServiceCollection services)
    {
        var registry = services.FirstOrDefault(descriptor => descriptor.ServiceType == typeof(DbContextRegistry))?.ImplementationInstance as DbContextRegistry;
        if (registry is null)
        {
            registry = new DbContextRegistry();
            services.AddSingleton(registry);
        }
        return registry;
    }
}
