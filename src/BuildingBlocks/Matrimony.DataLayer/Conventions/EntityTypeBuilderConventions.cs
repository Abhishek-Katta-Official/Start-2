using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Matrimony.SharedKernel;

namespace Matrimony.DataLayer.Conventions;

public static class EntityTypeBuilderConventions
{
    public static void ApplyEntityConventions(this EntityTypeBuilder builder, Type clrType, MatrimonyDbContext context)
    {
        builder.ConfigureIdentity();
        builder.ConfigureAuditColumns(clrType);
        builder.ConfigureTenantIndex(clrType);
        builder.ApplyQueryFilter(QueryFilterFactory.Create(clrType, context));
    }

    private static void ConfigureIdentity(this EntityTypeBuilder builder)
    {
        builder.HasKey(nameof(Entity.Id));
        builder.Property(nameof(Entity.Id)).ValueGeneratedNever();
        builder.Ignore(nameof(Entity.DomainEvents));
        builder.Property<byte[]>(EntityConventions.RowVersionColumn).IsRowVersion();
    }

    private static void ConfigureAuditColumns(this EntityTypeBuilder builder, Type clrType)
    {
        var columns = typeof(IAuditable).IsAssignableFrom(clrType) ? [nameof(IAuditable.CreatedBy), nameof(IAuditable.UpdatedBy)] : Array.Empty<string>();
        var deleted = typeof(ISoftDeletable).IsAssignableFrom(clrType) ? [nameof(ISoftDeletable.DeletedBy)] : Array.Empty<string>();
        foreach (var column in columns.Concat(deleted))
        {
            builder.Property(column).HasMaxLength(128);
        }
    }

    private static void ConfigureTenantIndex(this EntityTypeBuilder builder, Type clrType)
    {
        if (typeof(ITenantScoped).IsAssignableFrom(clrType))
        {
            builder.HasIndex(nameof(ITenantScoped.TenantId));
        }
    }

    private static void ApplyQueryFilter(this EntityTypeBuilder builder, System.Linq.Expressions.LambdaExpression? filter)
    {
        if (filter is not null)
        {
            builder.HasQueryFilter(filter);
        }
    }
}
