namespace Matrimony.Interest.Models.ValueObjects;

public sealed record InterestRequestStatistics(int TotalCount, int ActiveCount, int ArchivedCount, int OpenConnectionCount, IReadOnlyDictionary<string, int> CountsByStatus);
