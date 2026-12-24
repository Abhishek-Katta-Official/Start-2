namespace Matrimony.Verification.DTOs.Responses;

public sealed record VerificationCaseResponse(
    Guid Id,
    string CaseNumber,
    string TypeCode,
    string Title,
    string ClaimValue,
    string Status,
    string? StatusMessage,
    bool IsCurrent,
    DateTimeOffset RequestedOn,
    DateTimeOffset? SubmittedOn,
    DateTimeOffset? DecidedOn,
    DateTimeOffset? ValidUntil,
    IReadOnlyList<VerificationEvidenceResponse> Evidence,
    IReadOnlyList<string> AvailableActions);
