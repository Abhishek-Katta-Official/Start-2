namespace Matrimony.Payment.DTOs.Responses;

public sealed record PaymentRefundResponse(
    Guid Id, Guid PaymentOrderId, string RefundNumber, long AmountMinorUnits, string Currency, string Reason, string Status, Guid RequestedByUserId, DateTimeOffset RequestedOn,
    Guid? DecidedByUserId, DateTimeOffset? DecidedOn, string? DecisionNote, string? GatewayRefundReference, string? FailureCode, DateTimeOffset? CompletedOn);
