using Matrimony.Payment.DTOs.Responses;

namespace Matrimony.Payment.BusinessLogicServices.Interfaces;

public interface IPaymentQueryService
{
    Task<IReadOnlyList<PaymentOrderResponse>> ListMineAsync(Guid userId, CancellationToken cancellationToken);

    Task<PaymentOrderDetailResponse> FindMineAsync(Guid userId, Guid orderId, CancellationToken cancellationToken);

    Task<IReadOnlyList<PaymentOrderResponse>> ListAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<PaymentOrderResponse>> ListInScopeAsync(Guid staffUserId, string? status, CancellationToken cancellationToken);

    Task<PaymentOrderReviewResponse> ReviewAsync(Guid orderId, CancellationToken cancellationToken);

    Task<PaymentOrderReviewResponse> ReviewInScopeAsync(Guid staffUserId, Guid orderId, CancellationToken cancellationToken);

    Task<IReadOnlyList<PaymentWebhookReceiptResponse>> ListWebhookReceiptsAsync(CancellationToken cancellationToken);

    PaymentGatewayResponse DescribeGateway();

    Task<PaymentStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken);

    Task<PaymentStatisticsResponse> CalculateStatisticsInScopeAsync(Guid staffUserId, CancellationToken cancellationToken);
}
