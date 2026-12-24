namespace Matrimony.Verification.DTOs.Responses;

public sealed record VerificationCentreResponse(IReadOnlyList<VerificationTypeResponse> Types, IReadOnlyList<VerificationCaseResponse> Cases);
