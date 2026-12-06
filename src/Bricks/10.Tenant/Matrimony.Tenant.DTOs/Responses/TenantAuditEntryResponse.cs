namespace Matrimony.Tenant.DTOs.Responses;

public sealed record TenantAuditEntryResponse(Guid Id, string Action, Guid? ActorUserId, string? Reason, string? ChangeSummary, DateTimeOffset OccurredOn);
