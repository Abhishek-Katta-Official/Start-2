using Matrimony.Interest.DTOs.Requests;
using Matrimony.Interest.DTOs.Responses;

namespace Matrimony.Interest.BusinessLogicServices.Interfaces;

public interface IEngagementSettingsService
{
    Task<EngagementSettingsResponse> ReadAsync(CancellationToken cancellationToken);

    Task<EngagementSettingsResponse> UpdateAsync(EngagementSettingsRequest request, CancellationToken cancellationToken);
}
