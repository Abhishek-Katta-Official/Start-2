namespace Matrimony.DataLayer.Auditing;

public sealed record AuditStamp(DateTimeOffset Now, string UserId, Guid? TenantId);
