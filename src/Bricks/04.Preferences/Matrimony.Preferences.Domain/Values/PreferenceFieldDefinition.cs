using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Rules;

namespace Matrimony.Preferences.Domain.Values;

public sealed record PreferenceFieldDefinition(string Code, PreferenceSectionCode Section, string Label, PreferenceDataType DataType, int DisplayOrder)
{
    public IReadOnlyList<PreferenceOperator> Operators { get; init; } = PreferenceOperatorRules.ListOperators(DataType);

    public IReadOnlyList<PreferenceMatchMode> Modes { get; init; } = PreferenceOperatorRules.ListModes(DataType);

    public PreferenceMatchMode DefaultMode { get; init; } = PreferenceMatchMode.Preferred;

    public decimal? DefaultWeight { get; init; } = 10;

    public bool IsSystem { get; init; }

    public bool IsSensitive { get; init; }

    public bool IsSearchable { get; init; } = true;

    public bool IsScorable { get; init; } = true;

    public bool IsEnabledByDefault { get; init; } = true;

    public bool IsRequiredByDefault { get; init; }

    public UnknownDataPolicy UnknownPolicy { get; init; } = UnknownDataPolicy.Pass;

    public decimal? MinValue { get; init; }

    public decimal? MaxValue { get; init; }

    public IReadOnlyList<string> Options { get; init; } = [];

    public IReadOnlyList<string> Suggestions { get; init; } = [];

    public IReadOnlyList<string> Units { get; init; } = [];

    public string? ParentCode { get; init; }

    public string HelpText { get; init; } = string.Empty;

    public bool HasNumericRange => DataType is PreferenceDataType.Integer or PreferenceDataType.Decimal or PreferenceDataType.Geo;

    public bool HasStrictOptions => Options.Count > 0;
}
