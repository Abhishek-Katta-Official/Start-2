using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.Domain.Enums;

namespace Matrimony.Preferences.Domain.Repositories;

public interface IPreferenceFieldSettingRepository
{
    Task<IReadOnlyList<PreferenceFieldSetting>> ListAsync(PreferenceConfigurationScope scope, Guid? scopeId, CancellationToken cancellationToken);

    PreferenceFieldSetting Add(PreferenceFieldSetting setting);

    void Remove(PreferenceFieldSetting setting);

    PreferenceConfigurationRevision AddRevision(PreferenceConfigurationRevision revision);

    Task<int> FindLatestRevisionAsync(PreferenceConfigurationScope scope, Guid? scopeId, CancellationToken cancellationToken);

    Task<IReadOnlyList<PreferenceConfigurationRevision>> ListRevisionsAsync(PreferenceConfigurationScope scope, Guid? scopeId, CancellationToken cancellationToken);
}
