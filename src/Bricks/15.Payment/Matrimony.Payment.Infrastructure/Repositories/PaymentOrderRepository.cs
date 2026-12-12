using Matrimony.Payment.Domain.Entities;
using Matrimony.Payment.Domain.Enums;
using Matrimony.Payment.Domain.Repositories;
using Matrimony.Payment.Domain.Values;
using Matrimony.Payment.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Payment.Infrastructure.Repositories;

public sealed class PaymentOrderRepository(PaymentDbContext context) : IPaymentOrderRepository
{
    public void Add(PaymentOrder order) => context.PaymentOrders.Add(order);

    public Task<PaymentOrder?> FindAsync(Guid orderId, CancellationToken cancellationToken) =>
        context.PaymentOrders.FirstOrDefaultAsync(order => order.Id == orderId, cancellationToken);

    public Task<PaymentOrder?> FindByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken) =>
        context.PaymentOrders.FirstOrDefaultAsync(order => order.IdempotencyKey == idempotencyKey, cancellationToken);

    public Task<PaymentOrder?> FindByGatewayOrderAsync(string gateway, string gatewayOrderReference, CancellationToken cancellationToken) =>
        context.PaymentOrders.FirstOrDefaultAsync(order => order.Gateway == gateway && order.GatewayOrderReference == gatewayOrderReference, cancellationToken);

    public async Task<IReadOnlyList<PaymentOrder>> ListByPayerAsync(Guid payerUserId, CancellationToken cancellationToken) =>
        await context.PaymentOrders.AsNoTracking().Where(order => order.PayerUserId == payerUserId).OrderByDescending(order => order.CreatedOn).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<PaymentOrder>> ListAsync(int take, CancellationToken cancellationToken) =>
        await context.PaymentOrders.AsNoTracking().OrderByDescending(order => order.CreatedOn).Take(take).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<PaymentOrder>> ListInScopeAsync(PaymentScope scope, PaymentOrderStatus? status, int take, CancellationToken cancellationToken) =>
        await context.PaymentOrders.AsNoTracking().WithinScope(scope).Where(order => status == null || order.Status == status).OrderByDescending(order => order.CreatedOn).Take(take).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<PaymentOrder>> ListOpenExpiredAsync(DateTimeOffset now, int take, CancellationToken cancellationToken) =>
        await context.PaymentOrders
            .Where(order => (order.Status == PaymentOrderStatus.Created || order.Status == PaymentOrderStatus.Pending) && order.ExpiresOn <= now)
            .Take(take)
            .ToListAsync(cancellationToken);
}
