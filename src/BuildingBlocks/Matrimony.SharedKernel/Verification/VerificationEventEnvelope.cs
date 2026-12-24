namespace Matrimony.SharedKernel.Verification;

public sealed record VerificationEventEnvelope(Guid EventId, string EventType, int EventVersion, Guid CaseId, Guid MemberUserId, string TypeCode, DateTimeOffset OccurredOn);
