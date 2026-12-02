using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Values;

namespace Matrimony.Preferences.Domain.Rules;

public static class PreferenceFieldConfigurationRules
{
    public static EffectivePreferenceField Apply(EffectivePreferenceField current, PreferenceFieldOverride? setting) =>
        setting is null
            ? current
            : current with
            {
                Label = setting.Label ?? current.Label,
                HelpText = setting.HelpText ?? current.HelpText,
                Placeholder = setting.Placeholder ?? current.Placeholder,
                DisplayOrder = setting.DisplayOrder ?? current.DisplayOrder,
                Visible = !current.IsLockedOff && (current.Definition.IsSystem || (setting.Visible ?? current.Visible)),
                Enabled = !current.IsLockedOff && (current.Definition.IsSystem || (setting.Enabled ?? current.Enabled)),
                Required = current.Required || (setting.Required ?? false),
                Searchable = current.Searchable && (setting.Searchable ?? true),
                Scorable = current.Scorable && (setting.Scorable ?? true),
                Modes = Narrow(current.Modes, setting.Modes),
                Operators = Narrow(current.Operators, setting.Operators),
                DefaultMode = PickDefault(Narrow(current.Modes, setting.Modes), setting.DefaultMode ?? current.DefaultMode),
                MinValue = Tighter(current.MinValue, setting.MinValue, Math.Max),
                MaxValue = Tighter(current.MaxValue, setting.MaxValue, Math.Min),
                IsLockedOff = current.IsLockedOff || (!current.Definition.IsSystem && (setting.Enabled == false || setting.Visible == false)),
            };

    public static IReadOnlyList<EffectivePreferenceField> Resolve(IReadOnlyList<IReadOnlyList<PreferenceFieldOverride>> layers) =>
        PreferenceFieldCatalogue.All
            .Select(definition => layers.Aggregate(EffectivePreferenceField.FromDefinition(definition), (current, layer) => Apply(current, Find(layer, definition.Code))))
            .OrderBy(field => field.DisplayOrder)
            .ToList();

    public static PreferenceFieldOverride? Find(IReadOnlyList<PreferenceFieldOverride> layer, string fieldCode) =>
        layer.FirstOrDefault(setting => string.Equals(setting.FieldCode, fieldCode, StringComparison.OrdinalIgnoreCase));

    private static IReadOnlyList<T> Narrow<T>(IReadOnlyList<T> current, IReadOnlyList<T>? requested) =>
        requested is { Count: > 0 } ? current.Intersect(requested).ToList() : current;

    private static PreferenceMatchMode PickDefault(IReadOnlyList<PreferenceMatchMode> modes, PreferenceMatchMode wanted) =>
        modes.Contains(wanted) ? wanted : modes.FirstOrDefault(PreferenceMatchMode.Informational);

    private static decimal? Tighter(decimal? current, decimal? requested, Func<decimal, decimal, decimal> pick) =>
        current is { } existing && requested is { } wanted ? pick(existing, wanted) : requested ?? current;
}
