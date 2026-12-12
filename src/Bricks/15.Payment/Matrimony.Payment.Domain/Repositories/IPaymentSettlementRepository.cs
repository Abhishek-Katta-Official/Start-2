using Matrimony.Payment.Domain.Entities;
using Matrimony.Payment.Domain.Enums;
using Matrimony.Payment.Domain.Values;

namespace Matrimony.Payment.Domain.Repositories;

public interface IPaymentSettlementRepository
{
    void AddRefund(PaymentRefund refund);

    void AddOfflinePayment(OfflinePayment payment);

    Task<PaymentRefund?> FindRefundAsync(Guid refundId, CancellationToken cancellationToken);

    Task<OfflinePayment?> FindOfflinePaymentAsync(Guid offlinePaymentId, CancellationToken cancellationToken);

    Task<int> CountRefundsAsync(Guid orderId, CancellationToken cancellationToken);

    Task<bool> HasRecordedOfflinePaymentAsync(Guid orderId, CancellationToken cancellationToken);

    Task<IReadOnlyList<PaymentRefund>> ListRefundsAsync(PaymentScope scope, PaymentRefundStatus? status, int take, CancellationToken cancellationToken);

    Task<IReadOnlyList<OfflinePayment>> ListOfflinePaymentsAsync(PaymentScope scope, OfflinePaymentStatus? status, int take, CancellationToken cancellationToken);

    Task<IReadOnlyList<PaymentRefund>> ListRefundsForOrderAsync(Guid orderId, CancellationToken cancellationToken);

    Task<IReadOnlyList<OfflinePayment>> ListOfflinePaymentsForOrderAsync(Guid orderId, CancellationToken cancellationToken);
}
