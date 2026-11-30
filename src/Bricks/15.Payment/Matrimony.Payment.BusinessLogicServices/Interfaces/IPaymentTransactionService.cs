using Matrimony.Payment.DTOs.Responses;

namespace Matrimony.Payment.BusinessLogicServices.Interfaces;

public interface IPaymentTransactionService
{
    Task<PaymentTransactionResponse> CreateAsync(CancellationToken cancellationToken);

    Task<PaymentTransactionResponse?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<PaymentTransactionResponse>> ListAsync(CancellationToken cancellationToken);

    Task<PaymentTransactionStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken);
}
