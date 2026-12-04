namespace Matrimony.Interest.Domain.Values;

public sealed record InterestAuditEntry(string Action, Guid? InterestRequestId = null, Guid? ConnectionId = null, Guid? PolicyId = null, string? Reason = null, string? Metadata = null);
