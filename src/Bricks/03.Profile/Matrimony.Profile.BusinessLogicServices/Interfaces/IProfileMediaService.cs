using Matrimony.Profile.Domain.Values;
using Matrimony.Profile.DTOs.Requests;
using Matrimony.Profile.DTOs.Responses;

namespace Matrimony.Profile.BusinessLogicServices.Interfaces;

public interface IProfileMediaService
{
    Task<IReadOnlyList<ProfileMediaResponse>> ListAsync(Guid memberUserId, CancellationToken cancellationToken);

    Task<ProfileMediaResponse> UploadAsync(ProfileCommand command, ProfileUpload upload, CancellationToken cancellationToken);

    Task<IReadOnlyList<ProfileMediaResponse>> SetPrimaryAsync(ProfileCommand command, Guid mediaId, CancellationToken cancellationToken);

    Task<ProfileMediaResponse> ChangeVisibilityAsync(ProfileCommand command, Guid mediaId, MediaVisibilityRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyList<ProfileMediaResponse>> ReorderAsync(ProfileCommand command, ReorderPhotosRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyList<ProfileMediaResponse>> DeleteAsync(ProfileCommand command, Guid mediaId, CancellationToken cancellationToken);

    Task<ProfileFileContent> OpenAsync(Guid mediaId, Guid viewerUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<ProfileMediaResponse>> ListReviewQueueAsync(CancellationToken cancellationToken);

    Task<ProfileMediaResponse> ApproveAsync(Guid mediaId, Guid reviewerUserId, CancellationToken cancellationToken);

    Task<ProfileMediaResponse> RejectAsync(Guid mediaId, Guid reviewerUserId, RejectProfileRequest request, CancellationToken cancellationToken);
}
