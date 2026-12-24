namespace Matrimony.Verification.DTOs.Responses;

public sealed record VerificationReviewCaseResponse(
    VerificationQueueItemResponse Case,
    string ScopeStatement,
    IReadOnlyList<string> AcceptedEvidence,
    IReadOnlyList<VerificationEvidenceResponse> Evidence,
    IReadOnlyList<VerificationReviewResponse> Reviews,
    string? AppealDescription,
    IReadOnlyList<VerificationReasonResponse> Reasons,
    bool IsAssignedToMe,
    IReadOnlyList<Guid> OpenedEvidenceIds);
