using Matrimony.Profile.Domain.Enums;

namespace Matrimony.Profile.Domain.Values;

public sealed record EffectiveProfileField(
    ProfileFieldDefinition Definition,
    string Label,
    string? HelpText,
    string? Placeholder,
    int DisplayOrder,
    bool Visible,
    bool Editable,
    bool Required,
    bool PubliclyVisible,
    bool Searchable,
    decimal? MinValue,
    decimal? MaxValue,
    int? MinLength,
    int? MaxLength,
    string? Pattern)
{
    public string Code => Definition.Code;

    public ProfileSection Section => Definition.Section;

    public static EffectiveProfileField FromDefinition(ProfileFieldDefinition definition) =>
        new(definition, definition.Label, null, null, definition.DisplayOrder, true, true, definition.Required, definition.PubliclyVisible && definition.AllowsPublic, definition.Searchable, definition.MinValue, definition.MaxValue, null, definition.MaxLength, null);
}
