using Matrimony.Preferences.Domain.Values;
using Matrimony.Preferences.DTOs.Requests;
using Matrimony.Preferences.DTOs.Responses;

namespace Matrimony.Preferences.BusinessLogicServices.Interfaces;

public interface IPreferenceLifecycleService
{
    Task<PreferenceSetResponse> ActivateAsync(PreferenceCommand command, ActivatePreferencesRequest request, CancellationToken cancellationToken);

    Task<PreferenceSetResponse> PauseAsync(PreferenceCommand command, PreferenceReasonRequest request, CancellationToken cancellationToken);

    Task<PreferenceSetResponse> ArchiveAsync(PreferenceCommand command, PreferenceReasonRequest request, CancellationToken cancellationToken);

    Task<PreferenceSetResponse> RestoreAsync(PreferenceCommand command, PreferenceReasonRequest request, CancellationToken cancellationToken);

    Task<PreferenceSetResponse> ConfirmAsync(PreferenceCommand command, CancellationToken cancellationToken);
}
