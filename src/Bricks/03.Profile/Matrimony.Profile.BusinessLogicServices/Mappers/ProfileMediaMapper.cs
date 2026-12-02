using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.DTOs.Responses;

namespace Matrimony.Profile.BusinessLogicServices.Mappers;

public static class ProfileMediaMapper
{
    public static ProfileMediaResponse MapToResponse(this ProfileMedia media) =>
        new(media.Id, media.ProfileId, media.OwnerUserId, media.MediaType.ToString(), media.FileName, media.ContentType, media.SizeInBytes, media.IsPrimary, media.DisplayOrder, media.ApprovalStatus.ToString(), media.Visibility.ToString(), media.UploadedOn, media.RejectionReason, $"profiles/photos/{media.Id}/content");

    public static IReadOnlyList<ProfileMediaResponse> MapToResponses(this IEnumerable<ProfileMedia> media) =>
        media.OrderBy(item => item.DisplayOrder).Select(item => item.MapToResponse()).ToList();

    public static ProfileDocumentResponse MapToResponse(this ProfileDocument document) =>
        new(document.Id, document.ProfileId, document.OwnerUserId, document.DocumentType.ToString(), document.FileName, document.ContentType, document.SizeInBytes, document.ApprovalStatus.ToString(), document.UploadedOn, document.ReviewedOn, document.RejectionReason, $"profiles/documents/{document.Id}/content");

    public static IReadOnlyList<ProfileDocumentResponse> MapToResponses(this IEnumerable<ProfileDocument> documents) =>
        documents.Select(document => document.MapToResponse()).ToList();
}
