using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Repositories;
using Matrimony.Preferences.Domain.Rules;
using Matrimony.Preferences.Domain.Values;

namespace Matrimony.Preferences.BusinessLogicServices.Helpers;

public sealed class PreferenceFieldSettingWriter(IPreferenceFieldSettingRepository settings, PreferenceEventWriter events, PreferenceClock clock)
{
    public async Task ReplaceAsync(PreferenceScopeChange change, IReadOnlyList<EffectivePreferenceField> parent, CancellationToken cancellationToken)
    {
        PreferenceConfigurationValidator.Ensure(change.Overrides, parent);
        var existing = await settings.ListAsync(change.Scope, change.ScopeId, cancellationToken);
        var revision = await settings.FindLatestRevisionAsync(change.Scope, change.ScopeId, cancellationToken) + 1;
        Synchronize(existing, change, revision);
        settings.AddRevision(PreferenceConfigurationRevision.Record(change.Scope, change.ScopeId, revision, change.Summary, change.ActorUserId, clock.Now));
        events.WriteConfiguration(change.Scope.ToString(), change.ScopeId, revision);
    }

    private void Synchronize(IReadOnlyList<PreferenceFieldSetting> existing, PreferenceScopeChange change, int revision)
    {
        foreach (var stale in existing.Where(setting => PreferenceFieldConfigurationRules.Find(change.Overrides, setting.FieldCode) is null))
        {
            settings.Remove(stale);
        }
        foreach (var value in change.Overrides)
        {
            (existing.FirstOrDefault(setting => string.Equals(setting.FieldCode, value.FieldCode, StringComparison.OrdinalIgnoreCase)) ?? settings.Add(PreferenceFieldSetting.Create(change.Scope, change.ScopeId, PreferenceFieldCatalogue.Find(value.FieldCode)!.Code))).Change(value, revision);
        }
    }
}
