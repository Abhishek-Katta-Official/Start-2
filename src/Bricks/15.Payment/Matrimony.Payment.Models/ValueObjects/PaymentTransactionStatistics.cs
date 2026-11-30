namespace Matrimony.Payment.Models.ValueObjects;

public sealed record PaymentTransactionStatistics(int TotalCount, int ActiveCount, int ArchivedCount);
