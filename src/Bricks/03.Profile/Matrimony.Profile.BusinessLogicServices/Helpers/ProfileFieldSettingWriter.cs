using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.Domain.Rules;
using Matrimony.Profile.Domain.Values;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public sealed class ProfileFieldSettingWriter(IProfileFieldSettingRepository settings)
{
    public void Replace(ConfigurationScope scope, Guid? scopeId, ProfileConfigurationLayers layers, IReadOnlyList<ProfileFieldOverride> overrides)
    {
        ProfileConfigurationValidator.EnsureAllowed(ProfileFieldConfigurationRules.Resolve(layers.Parents), overrides);
        layers.Own.Where(setting => overrides.All(item => item.FieldCode != setting.FieldCode)).ToList().ForEach(settings.Remove);
        overrides.ToList().ForEach(item => Upsert(layers.Own, scope, scopeId, item));
    }

    private void Upsert(IReadOnlyList<ProfileFieldSetting> existing, ConfigurationScope scope, Guid? scopeId, ProfileFieldOverride value)
    {
        var setting = existing.FirstOrDefault(item => item.FieldCode == value.FieldCode) ?? settings.Add(ProfileFieldSetting.Create(scope, scopeId, value.FieldCode));
        setting.Change(value);
    }
}
