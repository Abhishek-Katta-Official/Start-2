namespace Matrimony.Crm.DTOs.Responses;

public sealed record CrmLeadStatisticsResponse(int TotalCount, int ActiveCount, int ArchivedCount);
