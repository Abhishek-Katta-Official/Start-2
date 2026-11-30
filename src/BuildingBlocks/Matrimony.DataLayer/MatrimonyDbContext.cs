using System.Linq.Expressions;
using Matrimony.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.DataLayer;

public abstract class MatrimonyDbContext(DbContextOptions options, ITenantContext tenantContext) : DbContext(options)
{
    public const string RowVersionColumn = "RowVersion";

    protected abstract string Schema { get; }

    public Guid? CurrentTenantId => tenantContext.TenantId;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);

        foreach (var entityType in modelBuilder.Model.GetEntityTypes().Where(type => typeof(Entity).IsAssignableFrom(type.ClrType)).ToList())
        {
            ConfigureEntity(modelBuilder, entityType.ClrType);
        }
    }

    private void ConfigureEntity(ModelBuilder modelBuilder, Type clrType)
    {
        var builder = modelBuilder.Entity(clrType);

        builder.HasKey(nameof(Entity.Id));
        builder.Property(nameof(Entity.Id)).ValueGeneratedNever();
        builder.Ignore(nameof(Entity.DomainEvents));
        builder.Property<byte[]>(RowVersionColumn).IsRowVersion();

        if (typeof(IAuditable).IsAssignableFrom(clrType))
        {
            builder.Property(nameof(IAuditable.CreatedBy)).HasMaxLength(128);
            builder.Property(nameof(IAuditable.UpdatedBy)).HasMaxLength(128);
        }

        if (typeof(ISoftDeletable).IsAssignableFrom(clrType))
        {
            builder.Property(nameof(ISoftDeletable.DeletedBy)).HasMaxLength(128);
        }

        if (typeof(ITenantScoped).IsAssignableFrom(clrType))
        {
            builder.HasIndex(nameof(ITenantScoped.TenantId));
        }

        var queryFilter = BuildQueryFilter(clrType);
        if (queryFilter is not null)
        {
            builder.HasQueryFilter(queryFilter);
        }
    }

    private LambdaExpression? BuildQueryFilter(Type clrType)
    {
        var entity = Expression.Parameter(clrType, "entity");
        Expression? condition = null;

        if (typeof(ISoftDeletable).IsAssignableFrom(clrType))
        {
            condition = Expression.Not(Expression.Property(entity, nameof(ISoftDeletable.IsDeleted)));
        }

        if (typeof(ITenantScoped).IsAssignableFrom(clrType))
        {
            var currentTenantId = Expression.Property(Expression.Constant(this), nameof(CurrentTenantId));
            var entityTenantId = Expression.Convert(Expression.Property(entity, nameof(ITenantScoped.TenantId)), typeof(Guid?));
            var tenantMatches = Expression.OrElse(
                Expression.Equal(currentTenantId, Expression.Constant(null, typeof(Guid?))),
                Expression.Equal(entityTenantId, currentTenantId));

            condition = condition is null ? tenantMatches : Expression.AndAlso(condition, tenantMatches);
        }

        return condition is null ? null : Expression.Lambda(condition, entity);
    }
}
