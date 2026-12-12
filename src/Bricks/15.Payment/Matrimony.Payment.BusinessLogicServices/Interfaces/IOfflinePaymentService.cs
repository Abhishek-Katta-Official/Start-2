using Matrimony.Payment.DTOs.Requests;
using Matrimony.Payment.DTOs.Responses;

namespace Matrimony.Payment.BusinessLogicServices.Interfaces;

public interface IOfflinePaymentService
{
    Task<OfflinePaymentResponse> RecordAsync(Guid staffUserId, Guid orderId, OfflinePaymentRequest request, CancellationToken cancellationToken);

    Task<OfflinePaymentResponse> ConfirmAsync(Guid staffUserId, Guid offlinePaymentId, PaymentDecisionRequest request, CancellationToken cancellationToken);

    Task<OfflinePaymentResponse> RejectAsync(Guid staffUserId, Guid offlinePaymentId, PaymentDecisionRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyList<OfflinePaymentResponse>> ListAsync(Guid staffUserId, string? status, CancellationToken cancellationToken);
}
