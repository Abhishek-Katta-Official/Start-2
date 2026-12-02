using Matrimony.Profile.Domain.Values;

namespace Matrimony.Profile.Domain.Rules;

public static class ProfileFieldConfigurationRules
{
    public static EffectiveProfileField Apply(EffectiveProfileField current, ProfileFieldOverride? setting) =>
        setting is null
            ? current
            : current with
            {
                Label = setting.Label ?? current.Label,
                HelpText = setting.HelpText ?? current.HelpText,
                Placeholder = setting.Placeholder ?? current.Placeholder,
                DisplayOrder = setting.DisplayOrder ?? current.DisplayOrder,
                Visible = current.Definition.IsProtected || current.Required || (setting.Required ?? false) || (setting.Visible ?? current.Visible),
                Editable = current.Editable && (setting.Editable ?? true),
                Required = current.Required || (setting.Required ?? false),
                PubliclyVisible = current.Definition.AllowsPublic && (setting.PubliclyVisible ?? current.PubliclyVisible),
                Searchable = current.Definition.AllowsPublic && (setting.Searchable ?? current.Searchable),
                MinValue = Tighter(current.MinValue, setting.MinValue, Math.Max),
                MaxValue = Tighter(current.MaxValue, setting.MaxValue, Math.Min),
                MinLength = setting.MinLength ?? current.MinLength,
                MaxLength = TighterLength(current.MaxLength, setting.MaxLength),
                Pattern = setting.Pattern ?? current.Pattern,
            };

    public static IReadOnlyList<EffectiveProfileField> Resolve(IReadOnlyList<IReadOnlyList<ProfileFieldOverride>> layers) =>
        ProfileFieldCatalogue.Defaults
            .Select(definition => layers.Aggregate(EffectiveProfileField.FromDefinition(definition), (current, layer) => Apply(current, layer.FirstOrDefault(setting => setting.FieldCode == definition.Code))))
            .OrderBy(field => field.DisplayOrder)
            .ToList();

    public static IReadOnlyList<string> ListViolations(EffectiveProfileField parent, ProfileFieldOverride setting) =>
        ProfileFieldGuardrails.ListViolations(parent, setting);

    private static decimal? Tighter(decimal? current, decimal? requested, Func<decimal, decimal, decimal> pick) =>
        current is { } existing && requested is { } wanted ? pick(existing, wanted) : requested ?? current;

    private static int? TighterLength(int? current, int? requested) =>
        current is { } existing && requested is { } wanted ? Math.Min(existing, wanted) : requested ?? current;
}
