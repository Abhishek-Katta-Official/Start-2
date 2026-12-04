using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Values;

namespace Matrimony.Search.Domain.Rules;

public static class SearchFieldConfigurationRules
{
    public static EffectiveSearchField Apply(EffectiveSearchField current, SearchFieldOverride? setting, bool isPlatform) =>
        setting is null
            ? current
            : current with
            {
                Label = setting.Label ?? current.Label,
                HelpText = setting.HelpText ?? current.HelpText,
                DisplayOrder = setting.DisplayOrder ?? current.DisplayOrder,
                IsEnabled = isPlatform ? setting.Enabled ?? current.IsEnabled : current.IsEnabled && (setting.Enabled ?? true),
                IsVisible = current.IsVisible && (setting.Visible ?? true),
                Operators = setting.Operators is { Count: > 0 } requested ? current.Operators.Intersect(requested).ToList() : current.Operators,
                MinValue = Tighter(current.MinValue, setting.MinValue, Math.Max),
                MaxValue = Tighter(current.MaxValue, setting.MaxValue, Math.Min),
            };

    public static IReadOnlyList<EffectiveSearchField> Resolve(IReadOnlyList<IReadOnlyList<SearchFieldOverride>> layers) =>
        SearchFieldCatalogue.All
            .Select(definition => ResolveField(definition, layers))
            .OrderBy(field => field.DisplayOrder)
            .ToList();

    public static IReadOnlyList<EffectiveSearchField> ForMembers(IReadOnlyList<EffectiveSearchField> fields) =>
        fields.Where(field => !field.Definition.IsStaffOnly).ToList();

    public static SearchFieldOverride? Find(IReadOnlyList<SearchFieldOverride> layer, string fieldCode) =>
        layer.FirstOrDefault(setting => string.Equals(setting.FieldCode, fieldCode, StringComparison.OrdinalIgnoreCase));

    public static bool IsPlatform(SearchConfigurationScope scope) => scope == SearchConfigurationScope.Platform;

    private static EffectiveSearchField ResolveField(SearchFieldDefinition definition, IReadOnlyList<IReadOnlyList<SearchFieldOverride>> layers) =>
        layers.Select((layer, index) => (Layer: layer, IsPlatform: index == 0))
            .Aggregate(EffectiveSearchField.FromDefinition(definition), (current, item) => Apply(current, Find(item.Layer, definition.Code), item.IsPlatform));

    private static decimal? Tighter(decimal? current, decimal? requested, Func<decimal, decimal, decimal> pick) =>
        current is { } existing && requested is { } wanted ? pick(existing, wanted) : requested ?? current;
}
