using Matrimony.PrivacySafety.DTOs.Requests;
using Matrimony.PrivacySafety.DTOs.Responses;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Interfaces;

public interface IPrivacyPreferenceService
{
    Task<PrivacyPreferenceResponse> ReadAsync(Guid userId, CancellationToken cancellationToken);

    Task<PrivacyPreferenceResponse> UpdateAsync(Guid userId, UpdatePrivacyPreferencesRequest request, CancellationToken cancellationToken);
}
