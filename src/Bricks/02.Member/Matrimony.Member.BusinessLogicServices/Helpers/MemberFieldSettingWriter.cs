using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Domain.Rules;
using Matrimony.Member.DTOs.Requests;

namespace Matrimony.Member.BusinessLogicServices.Helpers;

public sealed class MemberFieldSettingWriter(IMemberFieldSettingRepository settings)
{
    public async Task<IReadOnlyList<MemberFieldSetting>> ReplaceAsync(ConfigurationScope scope, Guid? scopeId, IReadOnlyList<FieldSettingRequest> fields, CancellationToken cancellationToken)
    {
        fields.ToList().ForEach(field => FieldConfigurationRules.EnsureAllowed(MemberFieldCatalogue.Require(field.PropertyName), field.Visible, field.Editable));
        var existing = await settings.ListAsync(scope, scopeId, cancellationToken);
        existing.Where(setting => fields.All(field => field.PropertyName != setting.PropertyName)).ToList().ForEach(settings.Remove);
        return fields.Select(field => Upsert(existing, scope, scopeId, field)).ToList();
    }

    private MemberFieldSetting Upsert(IReadOnlyList<MemberFieldSetting> existing, ConfigurationScope scope, Guid? scopeId, FieldSettingRequest field)
    {
        var setting = existing.FirstOrDefault(item => item.PropertyName == field.PropertyName) ?? settings.Add(MemberFieldSetting.Create(scope, scopeId, field.PropertyName));
        setting.Change(field.Label?.Trim(), field.HelpText?.Trim(), field.Placeholder?.Trim(), field.DisplayOrder, field.Visible, field.Editable, field.Required);
        return setting;
    }
}
