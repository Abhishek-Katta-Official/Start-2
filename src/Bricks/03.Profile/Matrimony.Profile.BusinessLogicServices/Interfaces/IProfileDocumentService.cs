using Matrimony.Profile.Domain.Values;
using Matrimony.Profile.DTOs.Requests;
using Matrimony.Profile.DTOs.Responses;

namespace Matrimony.Profile.BusinessLogicServices.Interfaces;

public interface IProfileDocumentService
{
    Task<IReadOnlyList<ProfileDocumentResponse>> ListAsync(Guid memberUserId, CancellationToken cancellationToken);

    Task<ProfileDocumentResponse> UploadAsync(ProfileCommand command, ProfileUpload upload, CancellationToken cancellationToken);

    Task<IReadOnlyList<ProfileDocumentResponse>> DeleteAsync(ProfileCommand command, Guid documentId, CancellationToken cancellationToken);

    Task<ProfileFileContent> OpenAsync(Guid documentId, Guid viewerUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<ProfileDocumentResponse>> ListReviewQueueAsync(CancellationToken cancellationToken);

    Task<ProfileDocumentResponse> ApproveAsync(Guid documentId, Guid reviewerUserId, CancellationToken cancellationToken);

    Task<ProfileDocumentResponse> RejectAsync(Guid documentId, Guid reviewerUserId, RejectProfileRequest request, CancellationToken cancellationToken);
}
