namespace Matrimony.Admin.DTOs.Responses;

public sealed record AuditEntryResponse(Guid Id, string Status, DateTimeOffset CreatedOn);
