using Matrimony.Profile.DTOs.Responses;

namespace Matrimony.Profile.BusinessLogicServices.Interfaces;

public interface IProfileViewService
{
    Task<ProfileViewResponse?> ViewAsync(Guid profileId, Guid viewerUserId, CancellationToken cancellationToken);

    Task<ProfileViewResponse> PreviewAsync(Guid memberUserId, CancellationToken cancellationToken);
}
