using Matrimony.Payment.Domain.Entities;
using Matrimony.Payment.Domain.Enums;
using Matrimony.Payment.Domain.Values;

namespace Matrimony.Payment.Domain.Repositories;

public interface IPaymentOrderRepository
{
    void Add(PaymentOrder order);

    Task<PaymentOrder?> FindAsync(Guid orderId, CancellationToken cancellationToken);

    Task<PaymentOrder?> FindByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken);

    Task<PaymentOrder?> FindByGatewayOrderAsync(string gateway, string gatewayOrderReference, CancellationToken cancellationToken);

    Task<IReadOnlyList<PaymentOrder>> ListByPayerAsync(Guid payerUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<PaymentOrder>> ListAsync(int take, CancellationToken cancellationToken);

    Task<IReadOnlyList<PaymentOrder>> ListInScopeAsync(PaymentScope scope, PaymentOrderStatus? status, int take, CancellationToken cancellationToken);

    Task<IReadOnlyList<PaymentOrder>> ListOpenExpiredAsync(DateTimeOffset now, int take, CancellationToken cancellationToken);
}
