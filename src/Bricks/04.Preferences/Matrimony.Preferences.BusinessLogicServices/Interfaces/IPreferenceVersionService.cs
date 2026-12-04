using Matrimony.Preferences.Domain.Values;
using Matrimony.Preferences.DTOs.Responses;

namespace Matrimony.Preferences.BusinessLogicServices.Interfaces;

public interface IPreferenceVersionService
{
    Task<IReadOnlyList<PreferenceVersionResponse>> ListVersionsAsync(PreferenceCommand command, CancellationToken cancellationToken);

    Task<PreferenceVersionDetailResponse> FindVersionAsync(PreferenceCommand command, int versionNumber, CancellationToken cancellationToken);

    Task<PreferenceVersionDetailResponse?> FindActiveVersionAsync(PreferenceCommand command, CancellationToken cancellationToken);

    Task<PreferenceSetResponse> RestoreVersionAsync(PreferenceCommand command, int versionNumber, CancellationToken cancellationToken);

    Task<IReadOnlyList<PreferenceChangeResponse>> ListHistoryAsync(PreferenceCommand command, CancellationToken cancellationToken);
}
