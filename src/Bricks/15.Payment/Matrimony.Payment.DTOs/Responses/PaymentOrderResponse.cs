namespace Matrimony.Payment.DTOs.Responses;

public sealed record PaymentOrderResponse(
    Guid Id, string OrderNumber, string Purpose, Guid BusinessReferenceId, long AmountMinorUnits, string Currency, string Status, string? Gateway, DateTimeOffset CreatedOn,
    DateTimeOffset ExpiresOn, DateTimeOffset? CapturedOn, string? FailureCode, Guid PayerUserId = default, long RefundedMinorUnits = 0, long RefundableMinorUnits = 0, Guid? TenantId = null, Guid? BranchId = null);
