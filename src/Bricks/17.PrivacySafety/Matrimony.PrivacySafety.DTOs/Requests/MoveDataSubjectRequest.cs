namespace Matrimony.PrivacySafety.DTOs.Requests;

public sealed record MoveDataSubjectRequest(string Status, string? Reason, string? VerificationReference);
