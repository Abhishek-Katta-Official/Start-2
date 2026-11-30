namespace Matrimony.PrivacySafety.DTOs.Responses;

public sealed record AbuseReportStatisticsResponse(int TotalCount, int ActiveCount, int ArchivedCount);
