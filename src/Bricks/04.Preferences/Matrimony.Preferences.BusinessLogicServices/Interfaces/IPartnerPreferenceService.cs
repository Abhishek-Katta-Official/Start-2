using Matrimony.Preferences.DTOs.Requests;
using Matrimony.Preferences.DTOs.Responses;

namespace Matrimony.Preferences.BusinessLogicServices.Interfaces;

public interface IPartnerPreferenceService
{
    Task<PartnerPreferenceResponse?> FindMineAsync(Guid userId, CancellationToken cancellationToken);

    Task<PartnerPreferenceResponse> SaveMineAsync(Guid userId, PartnerPreferenceRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyList<PartnerPreferenceResponse>> ListAsync(CancellationToken cancellationToken);

    Task<PartnerPreferenceStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken);
}
