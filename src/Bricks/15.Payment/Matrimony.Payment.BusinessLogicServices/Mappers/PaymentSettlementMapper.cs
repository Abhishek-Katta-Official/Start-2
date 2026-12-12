using Matrimony.Payment.Domain.Entities;
using Matrimony.Payment.Domain.Enums;
using Matrimony.Payment.Domain.Rules;
using Matrimony.Payment.Domain.Values;
using Matrimony.Payment.DTOs.Requests;
using Matrimony.Payment.DTOs.Responses;

namespace Matrimony.Payment.BusinessLogicServices.Mappers;

public static class PaymentSettlementMapper
{
    public static PaymentRefundResponse MapToResponse(this PaymentRefund refund) =>
        new(
            refund.Id, refund.PaymentOrderId, refund.RefundNumber, refund.AmountMinorUnits, refund.Currency, refund.Reason, refund.Status.ToString(), refund.RequestedByUserId, refund.RequestedOn,
            refund.DecidedByUserId, refund.DecidedOn, refund.DecisionNote, refund.GatewayRefundReference, refund.FailureCode, refund.CompletedOn);

    public static OfflinePaymentResponse MapToResponse(this OfflinePayment payment) =>
        new(
            payment.Id, payment.PaymentOrderId, payment.Method.ToString(), payment.Reference, payment.AmountMinorUnits, payment.Currency, payment.ReceivedOn, payment.Note, payment.Status.ToString(),
            payment.RecordedByUserId, payment.CreatedOn, payment.DecidedByUserId, payment.DecidedOn, payment.DecisionNote);

    public static RefundOpening MapToOpening(this RefundRequest request, PaymentOrder order, int earlierRefunds, Guid requestedByUserId) =>
        new($"{order.OrderNumber}-R{earlierRefunds + 1}", request.AmountMinorUnits, request.Reason ?? string.Empty, requestedByUserId);

    public static OfflinePaymentDetails MapToDetails(this OfflinePaymentRequest request) =>
        new(request.Method.ParseOrThrow<OfflinePaymentMethod>("method"), request.Reference ?? string.Empty, request.AmountMinorUnits, request.ReceivedOn, request.Note);

    public static TEnum? ParseFilter<TEnum>(this string? value)
        where TEnum : struct, Enum =>
        string.IsNullOrWhiteSpace(value) ? null : value.ParseOrThrow<TEnum>("status");

    private static TEnum ParseOrThrow<TEnum>(this string? value, string field)
        where TEnum : struct, Enum =>
        Enum.TryParse<TEnum>(value, true, out var parsed) && Enum.IsDefined(parsed)
            ? parsed
            : throw PaymentErrors.Invalid($"invalid_{field}", $"Use one of: {string.Join(", ", Enum.GetNames<TEnum>())}.");
}
