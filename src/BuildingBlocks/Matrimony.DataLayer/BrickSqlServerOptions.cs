using Microsoft.EntityFrameworkCore;

namespace Matrimony.DataLayer;

public static class BrickSqlServerOptions
{
    public static DbContextOptionsBuilder UseBrickSqlServer<TContext>(
        this DbContextOptionsBuilder builder,
        string connectionString,
        string schema)
        where TContext : MatrimonyDbContext =>
        builder.UseSqlServer(connectionString, sqlServer => sqlServer
            .MigrationsHistoryTable($"__{typeof(TContext).Name}Migrations", schema)
            .EnableRetryOnFailure(maxRetryCount: 5));
}
