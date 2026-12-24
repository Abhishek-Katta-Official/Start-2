using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Values;
using Matrimony.SharedKernel.Verification;

namespace Matrimony.Search.Domain.Rules;

public static class SearchFilterFormatter
{
    public static string Describe(SearchFilter filter, SearchFieldDefinition? field) =>
        field?.Code == SearchFieldCodes.ActivityLastActive ? $"Active in the last {filter.Values.FirstOrDefault()} days"
        : field?.Code == SearchFieldCodes.VerifiedDetails ? $"Checked: {string.Join(" or ", filter.Values.Select(DescribeCheck))}"
        : DescribeCondition(filter, field?.Label ?? filter.FieldCode, field?.DataType == SearchDataType.Boolean) + (filter.IncludeUnknown ? " (or not stated)" : string.Empty);

    private static string DescribeCheck(string typeCode) => typeCode switch
    {
        VerificationTypeCodes.Age => "age",
        VerificationTypeCodes.Education => "education",
        _ => "job",
    };

    private static string DescribeCondition(SearchFilter filter, string label, bool isFlag) => filter.Operator switch
    {
        SearchOperator.Between => $"{label} {filter.From:0}-{filter.To:0}",
        SearchOperator.GreaterThan => $"{label} above {filter.From:0}",
        SearchOperator.LessThan => $"{label} below {filter.To:0}",
        SearchOperator.Equals when filter.From is not null => $"{label} {filter.From:0}",
        SearchOperator.Equals when isFlag => $"{label}: {(filter.Values.FirstOrDefault() == "true" ? "yes" : "no")}",
        SearchOperator.Equals or SearchOperator.In => $"{label}: {string.Join(" or ", filter.Values)}",
        SearchOperator.NotEquals or SearchOperator.NotIn => $"{label}: not {string.Join(", ", filter.Values)}",
        SearchOperator.Contains => $"{label} contains {string.Join(" or ", filter.Values)}",
        SearchOperator.Exists => $"{label} stated",
        _ => $"{label} not stated",
    };
}
