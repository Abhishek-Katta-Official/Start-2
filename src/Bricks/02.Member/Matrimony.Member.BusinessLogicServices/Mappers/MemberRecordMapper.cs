using Matrimony.Member.Domain.Entities;
using Matrimony.Member.DTOs.Responses;

namespace Matrimony.Member.BusinessLogicServices.Mappers;

public static class MemberRecordMapper
{
    public static MemberRelationshipResponse MapToResponse(this MemberRelationship relationship, Guid seenFromMemberId, string? relatedMemberNumber) =>
        new(relationship.Id, seenFromMemberId, relationship.OtherMemberId(seenFromMemberId), relatedMemberNumber, relationship.TypeSeenFrom(seenFromMemberId).ToString(),
            relationship.Status.ToString(), relationship.IsVerified, relationship.CreatedOn);

    public static MemberConsentResponse MapToResponse(this MemberConsent consent) =>
        new(consent.Id, consent.ConsentType.ToString(), consent.ConsentVersion, consent.IsGranted, consent.CapturedOn, consent.WithdrawnOn, consent.CapturedByUserId, consent.CaptureChannel.ToString(), consent.EvidenceReference);

    public static IReadOnlyList<MemberConsentResponse> MapToResponses(this IEnumerable<MemberConsent> consents) => consents.Select(consent => consent.MapToResponse()).ToList();

    public static MemberMergeHistoryResponse MapToResponse(this MemberMergeHistory merge) =>
        new(merge.Id, merge.SourceMemberId, merge.TargetMemberId, merge.MergeReason, merge.MergedOn, merge.MergedByUserId, merge.MergeReference, merge.MergePlan);

    public static IReadOnlyList<MemberMergeHistoryResponse> MapToResponses(this IEnumerable<MemberMergeHistory> merges) => merges.Select(merge => merge.MapToResponse()).ToList();

    public static MemberDeletionRequestResponse MapToResponse(this MemberDeletionRequest request) =>
        new(request.Id, request.MemberId, request.RequestedByUserId, request.RequestType.ToString(), request.ReasonCode, request.Remarks, request.Status.ToString(),
            request.RequestedOn, request.ReviewedOn, request.ReviewedByUserId, request.ReviewRemarks, request.CompletedOn);

    public static IReadOnlyList<MemberDeletionRequestResponse> MapToResponses(this IEnumerable<MemberDeletionRequest> requests) => requests.Select(request => request.MapToResponse()).ToList();
}
