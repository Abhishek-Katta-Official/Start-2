using Matrimony.Profile.DTOs.Requests;
using Matrimony.Profile.DTOs.Responses;

namespace Matrimony.Profile.BusinessLogicServices.Interfaces;

public interface IMemberProfileService
{
    Task<ProfileSearchResponse> SearchAsync(Guid userId, ProfileSearchRequest request, CancellationToken cancellationToken);

    Task<ProfileSearchResponse> SearchAsStaffAsync(ProfileSearchRequest request, CancellationToken cancellationToken);

    Task<ProfileCardResponse?> FindCardAsync(Guid id, bool includeUnpublished, CancellationToken cancellationToken);

    Task<IReadOnlyList<ProfileCardResponse>> ListAsync(CancellationToken cancellationToken);

    Task<MemberProfileStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken);
}
