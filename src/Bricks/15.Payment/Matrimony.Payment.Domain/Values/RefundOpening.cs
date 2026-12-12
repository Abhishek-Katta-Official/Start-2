namespace Matrimony.Payment.Domain.Values;

public sealed record RefundOpening(string RefundNumber, long AmountMinorUnits, string Reason, Guid RequestedByUserId);
