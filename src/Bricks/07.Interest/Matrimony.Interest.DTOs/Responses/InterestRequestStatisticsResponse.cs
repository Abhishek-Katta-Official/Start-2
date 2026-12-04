namespace Matrimony.Interest.DTOs.Responses;

public sealed record InterestRequestStatisticsResponse(int TotalCount, int ActiveCount, int ArchivedCount, int OpenConnectionCount, IReadOnlyDictionary<string, int> CountsByStatus);
