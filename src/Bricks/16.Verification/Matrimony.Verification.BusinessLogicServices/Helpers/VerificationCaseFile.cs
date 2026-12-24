using Matrimony.Verification.Domain.Entities;

namespace Matrimony.Verification.BusinessLogicServices.Helpers;

public sealed record VerificationCaseFile(VerificationCase Case, IReadOnlyList<VerificationEvidence> Evidence, IReadOnlyList<VerificationReview> Reviews, VerificationAppeal? OpenAppeal, IReadOnlyList<Guid> OpenedEvidenceIds);
