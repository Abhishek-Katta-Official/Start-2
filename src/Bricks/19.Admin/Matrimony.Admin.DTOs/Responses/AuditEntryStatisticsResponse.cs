namespace Matrimony.Admin.DTOs.Responses;

public sealed record AuditEntryStatisticsResponse(int TotalCount, int ActiveCount, int ArchivedCount);
