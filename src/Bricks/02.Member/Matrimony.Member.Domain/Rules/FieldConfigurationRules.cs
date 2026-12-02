using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Values;

namespace Matrimony.Member.Domain.Rules;

public static class FieldConfigurationRules
{
    public static void EnsureAllowed(MemberFieldDefinition field, bool? visible, bool? editable)
    {
        if (field.IsProtected && (visible == false || editable == true))
        {
            throw RecordErrors.ProtectedField(field.PropertyName);
        }
    }

    public static MemberFieldDefinition Apply(MemberFieldDefinition field, MemberFieldSetting? setting) =>
        setting is null
            ? field
            : field with
            {
                Label = setting.Label ?? field.Label,
                HelpText = setting.HelpText ?? field.HelpText,
                Placeholder = setting.Placeholder ?? field.Placeholder,
                DisplayOrder = setting.DisplayOrder ?? field.DisplayOrder,
                Visible = field.IsProtected ? field.Visible : setting.Visible ?? field.Visible,
                Editable = field.Editable && (setting.Editable ?? true),
                Required = field.Required || (setting.Required ?? false)
            };

    public static IReadOnlyList<MemberFieldDefinition> Resolve(IReadOnlyList<IReadOnlyList<MemberFieldSetting>> layers) =>
        MemberFieldCatalogue.Defaults
            .Select(field => layers.Aggregate(field, (current, layer) => Apply(current, layer.FirstOrDefault(setting => setting.PropertyName == field.PropertyName))))
            .OrderBy(field => field.DisplayOrder)
            .ToList();
}
