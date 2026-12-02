using Matrimony.Profile.Domain.Values;
using Matrimony.Profile.DTOs.Requests;
using Matrimony.Profile.DTOs.Responses;

namespace Matrimony.Profile.BusinessLogicServices.Interfaces;

public interface IProfileLifecycleService
{
    Task<MyProfileResponse> SubmitAsync(ProfileCommand command, CancellationToken cancellationToken);

    Task<MyProfileResponse> PublishAsync(ProfileCommand command, CancellationToken cancellationToken);

    Task<MyProfileResponse> UnpublishAsync(ProfileCommand command, UnpublishProfileRequest request, CancellationToken cancellationToken);

    Task<MyProfileResponse> ArchiveAsync(ProfileCommand command, CancellationToken cancellationToken);

    Task<MyProfileResponse> RestoreAsync(ProfileCommand command, CancellationToken cancellationToken);

    Task<IReadOnlyList<ProfileCardResponse>> ListReviewQueueAsync(CancellationToken cancellationToken);

    Task<ProfileCardResponse> ApproveAsync(Guid profileId, Guid reviewerUserId, CancellationToken cancellationToken);

    Task<ProfileCardResponse> RejectAsync(Guid profileId, Guid reviewerUserId, RejectProfileRequest request, CancellationToken cancellationToken);
}
