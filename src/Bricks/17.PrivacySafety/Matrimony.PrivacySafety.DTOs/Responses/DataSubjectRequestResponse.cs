namespace Matrimony.PrivacySafety.DTOs.Responses;

public sealed record DataSubjectRequestResponse(Guid Id, Guid SubjectUserId, string RequestType, string Status, string? Details, DateTimeOffset RequestedOn, DateTimeOffset DueOn, DateTimeOffset? CompletedOn, string? DecisionReason);
