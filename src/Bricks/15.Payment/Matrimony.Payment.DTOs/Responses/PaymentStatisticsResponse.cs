namespace Matrimony.Payment.DTOs.Responses;

public sealed record PaymentStatisticsResponse(int TotalCount, int CapturedCount, int OpenCount, int FailedCount, long CapturedMinorUnits);
