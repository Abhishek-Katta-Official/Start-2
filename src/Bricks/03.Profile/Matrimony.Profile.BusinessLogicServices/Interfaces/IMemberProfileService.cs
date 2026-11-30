using Matrimony.Profile.DTOs.Responses;

namespace Matrimony.Profile.BusinessLogicServices.Interfaces;

public interface IMemberProfileService
{
    Task<MemberProfileResponse> CreateAsync(CancellationToken cancellationToken);

    Task<MemberProfileResponse?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberProfileResponse>> ListAsync(CancellationToken cancellationToken);

    Task<MemberProfileStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken);
}
