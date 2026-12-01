using Microsoft.EntityFrameworkCore;
using Matrimony.SharedKernel;

namespace Matrimony.DataLayer.Conventions;

public static class EntityConventions
{
    public const string RowVersionColumn = "RowVersion";

    public static void ApplyEntityConventions(this ModelBuilder modelBuilder, MatrimonyDbContext context)
    {
        var entityTypes = modelBuilder.Model.GetEntityTypes().Where(type => typeof(Entity).IsAssignableFrom(type.ClrType)).ToList();
        foreach (var entityType in entityTypes)
        {
            modelBuilder.Entity(entityType.ClrType).ApplyEntityConventions(entityType.ClrType, context);
        }
    }
}
