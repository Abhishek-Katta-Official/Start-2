using Matrimony.Payment.Domain.Entities;
using Matrimony.Payment.Domain.Values;

namespace Matrimony.Payment.Infrastructure.Repositories;

public static class PaymentScopeQueryExtensions
{
    public static IQueryable<TPlaced> WithinScope<TPlaced>(this IQueryable<TPlaced> query, PaymentScope scope)
        where TPlaced : class, IPaymentPlaced
    {
        var tenantIds = scope.TenantIds.ToList();
        var branchIds = scope.BranchIds.ToList();
        return scope.IsPlatformWide
            ? query
            : query.Where(item => item.TenantId != null && tenantIds.Contains(item.TenantId.Value) && (branchIds.Count == 0 || (item.BranchId != null && branchIds.Contains(item.BranchId.Value))));
    }
}
