namespace Matrimony.Tenant.DTOs.Responses;

public sealed record TenantStatusHistoryResponse(Guid Id, string? FromStatus, string ToStatus, string Action, string? Reason, Guid? ActorUserId, DateTimeOffset ChangedOn);
