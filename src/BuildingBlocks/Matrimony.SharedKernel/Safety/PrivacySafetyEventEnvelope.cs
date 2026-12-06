namespace Matrimony.SharedKernel.Safety;

public sealed record PrivacySafetyEventEnvelope(Guid EventId, string EventType, int EventVersion, Guid SubjectUserId, Guid? RelatedUserId, string? Code, DateTimeOffset OccurredOn);
