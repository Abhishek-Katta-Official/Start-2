using Matrimony.Payment.Domain.Entities;
using Matrimony.Payment.Domain.Rules;
using Matrimony.Payment.Domain.Values;
using Matrimony.SharedKernel.Authorization;

namespace Matrimony.Payment.BusinessLogicServices.Helpers;

public sealed class PaymentAccessGuard(IStaffScopeReader staffScopes)
{
    public async Task<PaymentScope> ReadScopeAsync(Guid staffUserId, CancellationToken cancellationToken)
    {
        var scope = await staffScopes.ReadAsync(staffUserId, cancellationToken);
        return new PaymentScope(scope.IsPlatformWide, scope.TenantIds, scope.BranchIds);
    }

    public async Task<TPlaced> RequireWithinScopeAsync<TPlaced>(Guid staffUserId, TPlaced? placed, CancellationToken cancellationToken)
        where TPlaced : class, IPaymentPlaced =>
        placed is not null && PaymentSettlementRules.IsWithin(await ReadScopeAsync(staffUserId, cancellationToken), placed.TenantId, placed.BranchId) ? placed : throw PaymentErrors.NotFound();

    public async Task<PaymentOrder> RequireRefundableByAsync(Guid actorUserId, bool isStaff, PaymentOrder? order, CancellationToken cancellationToken) =>
        isStaff ? await RequireWithinScopeAsync(actorUserId, order, cancellationToken)
            : order is not null && order.PayerUserId == actorUserId ? order : throw PaymentErrors.NotFound();
}
