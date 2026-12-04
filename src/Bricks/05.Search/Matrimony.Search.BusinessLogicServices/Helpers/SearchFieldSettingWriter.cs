using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Repositories;
using Matrimony.Search.Domain.Rules;
using Matrimony.Search.Domain.Values;

namespace Matrimony.Search.BusinessLogicServices.Helpers;

public sealed class SearchFieldSettingWriter(ISearchFieldSettingRepository settings, ISearchUnitOfWork unitOfWork, SearchClock clock)
{
    public async Task ReplaceAsync(SearchConfigurationScope scope, Guid? scopeId, IReadOnlyList<SearchFieldOverride> overrides, IReadOnlyList<EffectiveSearchField> parent, Guid actorUserId, CancellationToken cancellationToken)
    {
        SearchConfigurationValidator.Ensure(overrides, parent, SearchFieldConfigurationRules.IsPlatform(scope));
        var existing = await settings.ListAsync(scope, scopeId, cancellationToken);
        var revision = await settings.FindLatestRevisionAsync(scope, scopeId, cancellationToken) + 1;
        Synchronize(existing, scope, scopeId, overrides, revision);
        settings.AddRevision(SearchConfigurationRevision.Create(scope, scopeId, revision, actorUserId, overrides.Count, clock.Now));
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private void Synchronize(IReadOnlyList<SearchFieldSetting> existing, SearchConfigurationScope scope, Guid? scopeId, IReadOnlyList<SearchFieldOverride> overrides, int revision)
    {
        foreach (var stale in existing.Where(setting => SearchFieldConfigurationRules.Find(overrides, setting.FieldCode) is null))
        {
            settings.Remove(stale);
        }
        foreach (var value in overrides)
        {
            (existing.FirstOrDefault(setting => string.Equals(setting.FieldCode, value.FieldCode, StringComparison.OrdinalIgnoreCase)) ?? Track(SearchFieldSetting.Create(scope, scopeId, SearchFieldCatalogue.Find(value.FieldCode)!.Code))).Change(value, revision);
        }
    }

    private SearchFieldSetting Track(SearchFieldSetting setting)
    {
        settings.Add(setting);
        return setting;
    }
}
