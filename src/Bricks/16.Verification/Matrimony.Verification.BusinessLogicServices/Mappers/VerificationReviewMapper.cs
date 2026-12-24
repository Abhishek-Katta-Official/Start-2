using Matrimony.Verification.BusinessLogicServices.Helpers;
using Matrimony.Verification.Domain.Entities;
using Matrimony.Verification.Domain.Rules;
using Matrimony.Verification.DTOs.Responses;

namespace Matrimony.Verification.BusinessLogicServices.Mappers;

public static class VerificationReviewMapper
{
    private static readonly IReadOnlyList<VerificationReasonResponse> Reasons =
        VerificationReasonCodes.ForReviewers.Select(code => new VerificationReasonResponse(code, VerificationReasonCodes.Explain(code)!)).ToList();

    public static VerificationReviewCaseResponse MapToReviewCase(this VerificationCaseFile file, Guid staffUserId, IReadOnlyDictionary<Guid, string> names) =>
        new(
            file.Case.MapToQueueItem(names),
            VerificationTypeCatalogue.Require(file.Case.TypeCode).ScopeStatement,
            VerificationTypeCatalogue.Require(file.Case.TypeCode).AcceptedEvidence,
            file.Evidence.MapToResponses(),
            file.Reviews.Select(review => review.MapToResponse(names)).ToList(),
            file.OpenAppeal?.Description,
            Reasons,
            file.Case.AssignedReviewerUserId == staffUserId,
            file.OpenedEvidenceIds);

    public static VerificationReviewResponse MapToResponse(this VerificationReview review, IReadOnlyDictionary<Guid, string> names) =>
        new(review.Stage.ToString(), review.Decision.ToString(), review.ReasonCode, VerificationReasonCodes.Explain(review.ReasonCode), review.RestrictedNotes, names.GetValueOrDefault(review.ReviewerUserId), review.ReviewedOn);

    public static VerificationAuditEntryResponse MapToResponse(this VerificationAuditEntry entry, IReadOnlyDictionary<Guid, string> names) =>
        new(entry.Action, entry.ActorUserId is { } actor ? names.GetValueOrDefault(actor) : null, entry.EvidenceId, entry.Code, entry.OccurredOn);
}
