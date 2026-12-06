namespace Matrimony.Payment.Models.ValueObjects;

public sealed record PaymentStatistics(int TotalCount, int CapturedCount, int OpenCount, int FailedCount, long CapturedMinorUnits);
