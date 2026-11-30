namespace Matrimony.Reporting.DTOs.Responses;

public sealed record ReportDefinitionStatisticsResponse(int TotalCount, int ActiveCount, int ArchivedCount);
