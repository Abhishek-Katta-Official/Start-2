using Matrimony.Integrations.Abstractions.Payments;
using Matrimony.Payment.BusinessLogicServices.Helpers;
using Matrimony.Payment.BusinessLogicServices.Interfaces;
using Matrimony.Payment.BusinessLogicServices.Values;
using Matrimony.Payment.Domain.Enums;
using Matrimony.Payment.BusinessLogicServices.Mappers;
using Matrimony.Payment.Domain.Repositories;
using Matrimony.Payment.Domain.Rules;
using Matrimony.Payment.DTOs.Responses;
using PaymentOrder = Matrimony.Payment.Domain.Entities.PaymentOrder;

namespace Matrimony.Payment.BusinessLogicServices.Services;

public sealed class PaymentQueryService(IPaymentOrderRepository orders, IPaymentLedgerRepository ledger, IPaymentSettlementRepository settlements, PaymentAccessGuard guard, IPaymentGateway gateway) : IPaymentQueryService
{
    public const int ListSize = 500;

    public const int ReceiptListSize = 100;

    public const string WebhookPathTemplate = "/api/payments/webhooks/{0}";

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

    public async Task<IReadOnlyList<PaymentOrderResponse>> ListInScopeAsync(Guid staffUserId, string? status, CancellationToken cancellationToken) =>
        (await orders.ListInScopeAsync(await guard.ReadScopeAsync(staffUserId, cancellationToken), status.ParseFilter<PaymentOrderStatus>(), ListSize, cancellationToken)).Select(order => order.MapToResponse()).ToList();

    public async Task<PaymentOrderReviewResponse> ReviewAsync(Guid orderId, CancellationToken cancellationToken) =>
        await ReviewOrderAsync(await orders.FindAsync(orderId, cancellationToken) ?? throw PaymentErrors.NotFound(), cancellationToken);

    public async Task<PaymentOrderReviewResponse> ReviewInScopeAsync(Guid staffUserId, Guid orderId, CancellationToken cancellationToken) =>
        await ReviewOrderAsync(await guard.RequireWithinScopeAsync(staffUserId, await orders.FindAsync(orderId, cancellationToken), cancellationToken), cancellationToken);

    public async Task<IReadOnlyList<PaymentWebhookReceiptResponse>> ListWebhookReceiptsAsync(CancellationToken cancellationToken) =>
        (await ledger.ListReceiptsAsync(ReceiptListSize, cancellationToken)).Select(receipt => receipt.MapToResponse()).ToList();

    public PaymentGatewayResponse DescribeGateway() => gateway.Name.MapToGatewayResponse(string.Format(WebhookPathTemplate, gateway.Name));

    public async Task<PaymentStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        (await orders.ListAsync(int.MaxValue, cancellationToken)).MapToStatistics().MapToResponse();

    public async Task<PaymentStatisticsResponse> CalculateStatisticsInScopeAsync(Guid staffUserId, CancellationToken cancellationToken) =>
        (await orders.ListInScopeAsync(await guard.ReadScopeAsync(staffUserId, cancellationToken), null, int.MaxValue, cancellationToken)).MapToStatistics().MapToResponse();

    private async Task<PaymentOrderReviewResponse> ReviewOrderAsync(PaymentOrder order, CancellationToken cancellationToken) =>
        new PaymentOrderLedger(
            order, await ledger.ListTransactionsAsync(order.Id, cancellationToken), await ledger.ListReceiptsForOrderAsync(order.Id, cancellationToken),
            await settlements.ListRefundsForOrderAsync(order.Id, cancellationToken), await settlements.ListOfflinePaymentsForOrderAsync(order.Id, cancellationToken)).MapToReview();
}
