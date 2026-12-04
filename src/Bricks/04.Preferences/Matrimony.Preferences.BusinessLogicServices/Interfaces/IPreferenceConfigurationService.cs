using Matrimony.Preferences.Domain.Values;
using Matrimony.Preferences.DTOs.Requests;
using Matrimony.Preferences.DTOs.Responses;

namespace Matrimony.Preferences.BusinessLogicServices.Interfaces;

public interface IPreferenceConfigurationService
{
    Task<PreferenceConfigurationResponse> ReadEffectiveAsync(Guid? tenantId, Guid? branchId, CancellationToken cancellationToken);

    Task<PreferenceConfigurationResponse> ReadForMemberAsync(PreferenceCommand command, CancellationToken cancellationToken);

    IReadOnlyList<PreferenceSectionResponse> ListSections();

    Task<PreferenceScopeConfigurationResponse> ReadScopeAsync(string scope, Guid? scopeId, Guid actorUserId, CancellationToken cancellationToken);

    Task<PreferenceScopeConfigurationResponse> ReplaceScopeAsync(string scope, Guid? scopeId, ReplacePreferenceFieldOverridesRequest request, Guid actorUserId, CancellationToken cancellationToken);
}
