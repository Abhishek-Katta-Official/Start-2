namespace Matrimony.Verification.DTOs.Responses;

public sealed record VerificationReviewResponse(string Stage, string Decision, string? ReasonCode, string? ReasonMessage, string? RestrictedNotes, string? ReviewerName, DateTimeOffset ReviewedOn);
