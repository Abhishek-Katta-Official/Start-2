using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Matrimony.DataLayer;

public static class DatabaseMigrator
{
    public static async Task ApplyMigrationsAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        foreach (var contextType in services.GetRequiredService<DbContextRegistry>().ContextTypes)
        {
            await services.MigrateAsync(contextType, cancellationToken);
        }
    }

    private static async Task MigrateAsync(this IServiceProvider services, Type contextType, CancellationToken cancellationToken)
    {
        await using var scope = services.CreateAsyncScope();
        services.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(DatabaseMigrator)).LogInformation("Applying migrations for {Context}", contextType.Name);
        await ((DbContext)scope.ServiceProvider.GetRequiredService(contextType)).Database.MigrateAsync(cancellationToken);
    }
}
