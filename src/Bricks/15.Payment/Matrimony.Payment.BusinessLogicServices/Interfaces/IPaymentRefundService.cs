using Matrimony.Payment.DTOs.Requests;
using Matrimony.Payment.DTOs.Responses;

namespace Matrimony.Payment.BusinessLogicServices.Interfaces;

public interface IPaymentRefundService
{
    Task<PaymentRefundResponse> RequestAsync(Guid actorUserId, bool isStaff, Guid orderId, RefundRequest request, CancellationToken cancellationToken);

    Task<PaymentRefundResponse> ApproveAsync(Guid staffUserId, Guid refundId, PaymentDecisionRequest request, CancellationToken cancellationToken);

    Task<PaymentRefundResponse> RejectAsync(Guid staffUserId, Guid refundId, PaymentDecisionRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyList<PaymentRefundResponse>> ListAsync(Guid staffUserId, string? status, CancellationToken cancellationToken);
}
