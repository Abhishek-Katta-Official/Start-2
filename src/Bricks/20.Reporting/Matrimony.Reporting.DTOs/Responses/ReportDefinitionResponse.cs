namespace Matrimony.Reporting.DTOs.Responses;

public sealed record ReportDefinitionResponse(Guid Id, string Status, DateTimeOffset CreatedOn);
