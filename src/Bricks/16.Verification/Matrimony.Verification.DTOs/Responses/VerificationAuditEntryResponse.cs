namespace Matrimony.Verification.DTOs.Responses;

public sealed record VerificationAuditEntryResponse(string Action, string? ActorName, Guid? EvidenceId, string? Code, DateTimeOffset OccurredOn);
