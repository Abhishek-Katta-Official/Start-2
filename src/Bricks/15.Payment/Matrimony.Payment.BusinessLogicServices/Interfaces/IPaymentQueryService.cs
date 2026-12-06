using Matrimony.Payment.DTOs.Responses;

namespace Matrimony.Payment.BusinessLogicServices.Interfaces;

public interface IPaymentQueryService
{
    Task<IReadOnlyList<PaymentOrderResponse>> ListMineAsync(Guid userId, CancellationToken cancellationToken);

    Task<PaymentOrderDetailResponse> FindMineAsync(Guid userId, Guid orderId, CancellationToken cancellationToken);

    Task<IReadOnlyList<PaymentOrderResponse>> ListAsync(CancellationToken cancellationToken);

    Task<PaymentStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken);
}
