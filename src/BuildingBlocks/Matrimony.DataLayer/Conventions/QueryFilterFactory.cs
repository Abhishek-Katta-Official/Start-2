using System.Linq.Expressions;
using Matrimony.SharedKernel;

namespace Matrimony.DataLayer.Conventions;

public static class QueryFilterFactory
{
    public static LambdaExpression? Create(Type clrType, MatrimonyDbContext context)
    {
        var entity = Expression.Parameter(clrType, "entity");
        var conditions = new[] { CreateSoftDeleteCondition(clrType, entity), CreateTenantCondition(clrType, entity, context) }.OfType<Expression>().ToList();
        return conditions.Count == 0 ? null : Expression.Lambda(conditions.Aggregate(Expression.AndAlso), entity);
    }

    private static Expression? CreateSoftDeleteCondition(Type clrType, ParameterExpression entity) =>
        typeof(ISoftDeletable).IsAssignableFrom(clrType)
            ? Expression.Not(Expression.Property(entity, nameof(ISoftDeletable.IsDeleted)))
            : null;

    private static Expression? CreateTenantCondition(Type clrType, ParameterExpression entity, MatrimonyDbContext context)
    {
        if (!typeof(ITenantScoped).IsAssignableFrom(clrType))
        {
            return null;
        }

        var currentTenantId = Expression.Property(Expression.Constant(context), nameof(MatrimonyDbContext.CurrentTenantId));
        var entityTenantId = Expression.Convert(Expression.Property(entity, nameof(ITenantScoped.TenantId)), typeof(Guid?));
        return Expression.OrElse(Expression.Equal(currentTenantId, Expression.Constant(null, typeof(Guid?))), Expression.Equal(entityTenantId, currentTenantId));
    }
}
