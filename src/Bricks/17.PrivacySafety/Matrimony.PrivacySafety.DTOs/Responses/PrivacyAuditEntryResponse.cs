namespace Matrimony.PrivacySafety.DTOs.Responses;

public sealed record PrivacyAuditEntryResponse(Guid Id, Guid ActorUserId, Guid? SubjectUserId, string Action, string ResourceType, Guid? ResourceId, string Result, DateTimeOffset OccurredOn);
