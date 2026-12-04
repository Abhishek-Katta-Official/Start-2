using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Values;
using Matrimony.Search.DTOs.Responses;

namespace Matrimony.Search.BusinessLogicServices.Mappers;

public static class SearchFieldMapper
{
    public static IReadOnlyList<SearchFieldResponse> MapToResponses(this IEnumerable<EffectiveSearchField> fields, bool canUseAdvanced) =>
        fields.Select(field => field.MapToResponse(canUseAdvanced)).ToList();

    public static SearchFieldResponse MapToResponse(this EffectiveSearchField field, bool canUseAdvanced) =>
        new(
            field.Code,
            field.Definition.Section.ToString(),
            field.Label,
            field.HelpText,
            field.Definition.DataType.ToString(),
            field.Operators.Select(op => op.ToString()).ToList(),
            (field.Operators.Contains(field.Definition.DefaultOperator) ? field.Definition.DefaultOperator : field.Operators.FirstOrDefault()).ToString(),
            field.Definition.Options,
            field.MinValue,
            field.MaxValue,
            field.DisplayOrder,
            field.IsEnabled,
            field.IsVisible,
            field.Definition.IsAdvanced,
            field.Definition.IsSensitive,
            field.Definition.IsStaffOnly,
            field.Definition.IsAdvanced && !canUseAdvanced,
            field.Definition.DataType == SearchDataType.Lookup && !field.Definition.HasFixedOptions && !field.Definition.IsSensitive);
}
