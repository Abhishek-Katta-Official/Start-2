using Matrimony.Search.Domain.Enums;

namespace Matrimony.Search.Domain.Values;

public sealed record SearchFieldOverride(
    string FieldCode,
    string? Label,
    string? HelpText,
    int? DisplayOrder,
    bool? Visible,
    bool? Enabled,
    IReadOnlyList<SearchOperator>? Operators,
    decimal? MinValue,
    decimal? MaxValue);
