using Matrimony.Payment.BusinessLogicServices.Interfaces;
using Matrimony.Payment.BusinessLogicServices.Mappers;
using Matrimony.Payment.Domain.Repositories;
using Matrimony.Payment.Domain.Rules;
using Matrimony.Payment.DTOs.Responses;

namespace Matrimony.Payment.BusinessLogicServices.Services;

public sealed class PaymentQueryService(IPaymentOrderRepository orders, IPaymentLedgerRepository ledger) : IPaymentQueryService
{
    public const int ListSize = 500;

    public async Task<IReadOnlyList<PaymentOrderResponse>> ListMineAsync(Guid userId, CancellationToken cancellationToken) =>
        (await orders.ListByPayerAsync(userId, cancellationToken)).Select(order => order.MapToResponse()).ToList();

    public async Task<PaymentOrderDetailResponse> FindMineAsync(Guid userId, Guid orderId, CancellationToken cancellationToken)
    {
        var order = await orders.FindAsync(orderId, cancellationToken);
        if (order is null || order.PayerUserId != userId) throw PaymentErrors.NotFound();
        return new PaymentOrderDetailResponse(order.MapToResponse(), (await ledger.ListTransactionsAsync(order.Id, cancellationToken)).Select(transaction => transaction.MapToResponse()).ToList());
    }

    public async Task<IReadOnlyList<PaymentOrderResponse>> ListAsync(CancellationToken cancellationToken) =>
        (await orders.ListAsync(ListSize, cancellationToken)).Select(order => order.MapToResponse()).ToList();

    public async Task<PaymentStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        (await orders.ListAsync(int.MaxValue, cancellationToken)).MapToStatistics().MapToResponse();
}
