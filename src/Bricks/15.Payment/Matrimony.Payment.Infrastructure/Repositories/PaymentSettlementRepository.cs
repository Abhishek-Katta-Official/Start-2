using Matrimony.Payment.Domain.Entities;
using Matrimony.Payment.Domain.Enums;
using Matrimony.Payment.Domain.Repositories;
using Matrimony.Payment.Domain.Values;
using Matrimony.Payment.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Payment.Infrastructure.Repositories;

public sealed class PaymentSettlementRepository(PaymentDbContext context) : IPaymentSettlementRepository
{
    public void AddRefund(PaymentRefund refund) => context.PaymentRefunds.Add(refund);

    public void AddOfflinePayment(OfflinePayment payment) => context.OfflinePayments.Add(payment);

    public Task<PaymentRefund?> FindRefundAsync(Guid refundId, CancellationToken cancellationToken) =>
        context.PaymentRefunds.FirstOrDefaultAsync(refund => refund.Id == refundId, cancellationToken);

    public Task<OfflinePayment?> FindOfflinePaymentAsync(Guid offlinePaymentId, CancellationToken cancellationToken) =>
        context.OfflinePayments.FirstOrDefaultAsync(payment => payment.Id == offlinePaymentId, cancellationToken);

    public Task<int> CountRefundsAsync(Guid orderId, CancellationToken cancellationToken) =>
        context.PaymentRefunds.IgnoreQueryFilters().CountAsync(refund => refund.PaymentOrderId == orderId, cancellationToken);

    public Task<bool> HasRecordedOfflinePaymentAsync(Guid orderId, CancellationToken cancellationToken) =>
        context.OfflinePayments.AnyAsync(payment => payment.PaymentOrderId == orderId && payment.Status == OfflinePaymentStatus.Recorded, cancellationToken);

    public async Task<IReadOnlyList<PaymentRefund>> ListRefundsAsync(PaymentScope scope, PaymentRefundStatus? status, int take, CancellationToken cancellationToken) =>
        await context.PaymentRefunds.AsNoTracking().WithinScope(scope).Where(refund => status == null || refund.Status == status).OrderByDescending(refund => refund.RequestedOn).Take(take).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<OfflinePayment>> ListOfflinePaymentsAsync(PaymentScope scope, OfflinePaymentStatus? status, int take, CancellationToken cancellationToken) =>
        await context.OfflinePayments.AsNoTracking().WithinScope(scope).Where(payment => status == null || payment.Status == status).OrderByDescending(payment => payment.CreatedOn).Take(take).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<PaymentRefund>> ListRefundsForOrderAsync(Guid orderId, CancellationToken cancellationToken) =>
        await context.PaymentRefunds.AsNoTracking().Where(refund => refund.PaymentOrderId == orderId).OrderBy(refund => refund.RequestedOn).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<OfflinePayment>> ListOfflinePaymentsForOrderAsync(Guid orderId, CancellationToken cancellationToken) =>
        await context.OfflinePayments.AsNoTracking().Where(payment => payment.PaymentOrderId == orderId).OrderBy(payment => payment.CreatedOn).ToListAsync(cancellationToken);
}
