using Matrimony.Preferences.Domain.Enums;

namespace Matrimony.Preferences.Domain.Values;

public sealed record EffectivePreferenceField(
    PreferenceFieldDefinition Definition,
    string Label,
    string HelpText,
    string? Placeholder,
    int DisplayOrder,
    bool Visible,
    bool Enabled,
    bool Required,
    bool Searchable,
    bool Scorable,
    IReadOnlyList<PreferenceMatchMode> Modes,
    IReadOnlyList<PreferenceOperator> Operators,
    PreferenceMatchMode DefaultMode,
    decimal? MinValue,
    decimal? MaxValue,
    bool IsLockedOff = false)
{
    public string Code => Definition.Code;

    public bool IsAvailable => Visible && Enabled;

    public static EffectivePreferenceField FromDefinition(PreferenceFieldDefinition definition) =>
        new(definition, definition.Label, definition.HelpText, null, definition.DisplayOrder, definition.IsEnabledByDefault, definition.IsEnabledByDefault, definition.IsRequiredByDefault,
            definition.IsSearchable, definition.IsScorable, definition.Modes, definition.Operators, definition.DefaultMode, definition.MinValue, definition.MaxValue);
}
