using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Matrimony.DataLayer;

public static class DatabaseMigrator
{
    public static async Task ApplyMigrationsAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        var registry = services.GetRequiredService<DbContextRegistry>();
        var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(DatabaseMigrator));

        foreach (var contextType in registry.ContextTypes)
        {
            await using var scope = services.CreateAsyncScope();
            var context = (DbContext)scope.ServiceProvider.GetRequiredService(contextType);

            logger.LogInformation("Applying migrations for {Context}", contextType.Name);
            await context.Database.MigrateAsync(cancellationToken);
        }
    }
}
