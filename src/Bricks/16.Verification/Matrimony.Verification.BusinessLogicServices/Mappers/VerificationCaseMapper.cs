using Matrimony.SharedKernel.Verification;
using Matrimony.Verification.Domain.Entities;
using Matrimony.Verification.Domain.Rules;
using Matrimony.Verification.Domain.Values;
using Matrimony.Verification.DTOs.Responses;

namespace Matrimony.Verification.BusinessLogicServices.Mappers;

public static class VerificationCaseMapper
{
    public static VerificationCaseResponse MapToResponse(this VerificationCase item, IReadOnlyList<VerificationEvidence> evidence, DateTimeOffset now) =>
        new(
            item.Id,
            item.CaseNumber,
            item.TypeCode,
            VerificationTypeCatalogue.Require(item.TypeCode).Title,
            item.ClaimValue,
            item.Status.ToString(),
            VerificationReasonCodes.Explain(item.StatusReasonCode),
            item.IsCurrent(now),
            item.RequestedOn,
            item.SubmittedOn,
            item.DecidedOn,
            item.ValidUntil,
            evidence.MapToResponses(),
            VerificationActionRules.ListFor(item, evidence.Count, now));

    public static IReadOnlyList<VerificationEvidenceResponse> MapToResponses(this IReadOnlyList<VerificationEvidence> evidence) =>
        evidence.Select(file => new VerificationEvidenceResponse(file.Id, file.FileName, file.ContentType, file.SizeInBytes, file.UploadedOn, file.PurgedOn is not null)).ToList();

    public static VerificationQueueItemResponse MapToQueueItem(this VerificationCase item, IReadOnlyDictionary<Guid, string> names) =>
        new(
            item.Id,
            item.CaseNumber,
            item.MemberUserId,
            names.GetValueOrDefault(item.MemberUserId) ?? "Member",
            item.TypeCode,
            VerificationTypeCatalogue.Require(item.TypeCode).Title,
            item.ClaimValue,
            item.Status.ToString(),
            item.SubmittedOn,
            item.AssignedReviewerUserId,
            item.AssignedReviewerUserId is { } reviewer ? names.GetValueOrDefault(reviewer) : null);

    public static VerifiedAttribute MapToVerifiedAttribute(this VerificationCase item) =>
        VerificationTypeCatalogue.Require(item.TypeCode) is var type
            ? new VerifiedAttribute(type.Code, type.BadgeLabel, type.ScopeStatement, VerificationTypeDefinition.ManualMethod, item.DecidedOn!.Value, item.ValidUntil)
            : throw VerificationErrors.NotFound();
}
