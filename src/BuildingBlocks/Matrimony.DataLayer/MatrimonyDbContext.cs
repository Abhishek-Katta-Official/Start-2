using Matrimony.DataLayer.Conventions;
using Matrimony.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.DataLayer;

public abstract class MatrimonyDbContext(DbContextOptions options, ITenantContext tenantContext) : DbContext(options)
{
    protected abstract string Schema { get; }

    public Guid? CurrentTenantId => tenantContext.TenantId;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);
        modelBuilder.ApplyEntityConventions(this);
    }
}
