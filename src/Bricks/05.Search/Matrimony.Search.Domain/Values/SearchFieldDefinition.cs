using System.Linq.Expressions;
using Matrimony.Search.Domain.Enums;

namespace Matrimony.Search.Domain.Values;

public sealed record SearchFieldDefinition(
    string Code,
    SearchSectionCode Section,
    string Label,
    SearchDataType DataType,
    LambdaExpression Selector,
    int DisplayOrder,
    IReadOnlyList<SearchOperator> Operators,
    string SourceField,
    bool IsAdvanced = false,
    bool IsSensitive = false,
    bool IsStaffOnly = false,
    bool IsEnabledByDefault = true,
    decimal? MinValue = null,
    decimal? MaxValue = null,
    IReadOnlyList<string>? Options = null,
    string? HelpText = null)
{
    public SearchOperator DefaultOperator => Operators[0];

    public bool HasFixedOptions => Options is { Count: > 0 };

    public bool IsNumeric => DataType == SearchDataType.Number;
}
