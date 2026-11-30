namespace Matrimony.Crm.DTOs.Responses;

public sealed record CrmLeadResponse(Guid Id, string Status, DateTimeOffset CreatedOn);
