using Matrimony.Preferences.Domain.Values;
using Matrimony.Preferences.DTOs.Requests;
using Matrimony.Preferences.DTOs.Responses;

namespace Matrimony.Preferences.BusinessLogicServices.Interfaces;

public interface IPartnerPreferenceService
{
    Task<PreferenceSetResponse?> FindAsync(PreferenceCommand command, CancellationToken cancellationToken);

    Task<PreferenceSetResponse?> FindMineAsync(Guid userId, CancellationToken cancellationToken);

    Task<PreferenceSetResponse> CreateAsync(PreferenceCommand command, CreatePreferenceSetRequest request, CancellationToken cancellationToken);

    Task<PreferenceSetResponse> SaveLegacyAsync(PreferenceCommand command, PartnerPreferenceRequest request, CancellationToken cancellationToken);

    Task<PreferenceSetResponse> ChangeSettingsAsync(PreferenceCommand command, PreferenceSettingsRequest request, CancellationToken cancellationToken);

    Task<PreferenceValidationResponse> ValidateAsync(PreferenceCommand command, CancellationToken cancellationToken);

    Task<IReadOnlyList<PreferenceSummaryLineResponse>> SummarizeAsync(PreferenceCommand command, CancellationToken cancellationToken);

    Task<IReadOnlyList<PreferenceSetSummaryResponse>> ListAsync(Guid? staffUserId, CancellationToken cancellationToken);

    Task<PartnerPreferenceStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken);

    Task<SharedPreferencesResponse?> FindSharedAsync(Guid ownerUserId, CancellationToken cancellationToken);
}
