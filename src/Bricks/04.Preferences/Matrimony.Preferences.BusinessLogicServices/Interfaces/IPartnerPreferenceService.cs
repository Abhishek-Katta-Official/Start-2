using Matrimony.Preferences.DTOs.Responses;

namespace Matrimony.Preferences.BusinessLogicServices.Interfaces;

public interface IPartnerPreferenceService
{
    Task<PartnerPreferenceResponse> CreateAsync(CancellationToken cancellationToken);

    Task<PartnerPreferenceResponse?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<PartnerPreferenceResponse>> ListAsync(CancellationToken cancellationToken);

    Task<PartnerPreferenceStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken);
}
