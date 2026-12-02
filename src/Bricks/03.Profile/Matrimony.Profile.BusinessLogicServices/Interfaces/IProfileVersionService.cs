using Matrimony.Profile.Domain.Values;
using Matrimony.Profile.DTOs.Responses;

namespace Matrimony.Profile.BusinessLogicServices.Interfaces;

public interface IProfileVersionService
{
    Task<IReadOnlyList<ProfileVersionResponse>> ListAsync(Guid memberUserId, CancellationToken cancellationToken);

    Task<MyProfileResponse> RestoreAsync(ProfileCommand command, int versionNumber, CancellationToken cancellationToken);
}
