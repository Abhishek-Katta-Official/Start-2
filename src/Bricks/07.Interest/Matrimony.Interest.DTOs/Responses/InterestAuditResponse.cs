namespace Matrimony.Interest.DTOs.Responses;

public sealed record InterestAuditResponse(Guid Id, string Action, Guid? InterestRequestId, Guid? ConnectionId, Guid? PolicyId, Guid ActorUserId, Guid? ActorMemberUserId, string? Reason, DateTimeOffset OccurredOn, string? CorrelationId);
