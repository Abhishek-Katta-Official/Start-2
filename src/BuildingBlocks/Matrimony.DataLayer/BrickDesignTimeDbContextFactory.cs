using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Matrimony.DataLayer;

public abstract class BrickDesignTimeDbContextFactory<TContext> : IDesignTimeDbContextFactory<TContext>
    where TContext : MatrimonyDbContext
{
    protected abstract string Schema { get; }

    public TContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<TContext>();
        options.UseBrickSqlServer<TContext>(DataLayerRegistration.ResolveConnectionString(null), Schema);
        return CreateContext(options.Options);
    }

    protected abstract TContext CreateContext(DbContextOptions<TContext> options);
}
