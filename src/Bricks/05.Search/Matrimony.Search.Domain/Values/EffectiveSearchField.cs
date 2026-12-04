using Matrimony.Search.Domain.Enums;

namespace Matrimony.Search.Domain.Values;

public sealed record EffectiveSearchField(
    SearchFieldDefinition Definition,
    string Label,
    string? HelpText,
    int DisplayOrder,
    bool IsEnabled,
    bool IsVisible,
    IReadOnlyList<SearchOperator> Operators,
    decimal? MinValue,
    decimal? MaxValue)
{
    public string Code => Definition.Code;

    public bool CanFilter => IsEnabled && IsVisible;

    public static EffectiveSearchField FromDefinition(SearchFieldDefinition definition) =>
        new(definition, definition.Label, definition.HelpText, definition.DisplayOrder, definition.IsEnabledByDefault, true, definition.Operators, definition.MinValue, definition.MaxValue);
}
