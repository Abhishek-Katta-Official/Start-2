namespace Matrimony.Payment.DTOs.Requests;

public sealed record RefundRequest(long AmountMinorUnits, string Reason);
