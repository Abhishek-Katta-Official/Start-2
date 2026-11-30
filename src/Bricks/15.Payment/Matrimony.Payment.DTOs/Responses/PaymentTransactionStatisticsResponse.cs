namespace Matrimony.Payment.DTOs.Responses;

public sealed record PaymentTransactionStatisticsResponse(int TotalCount, int ActiveCount, int ArchivedCount);
