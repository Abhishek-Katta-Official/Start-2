namespace Matrimony.Search.DTOs.Responses;

public sealed record SearchFilterResponse(string FieldCode, string Label, string Operator, IReadOnlyList<string> Values, decimal? From, decimal? To, bool IncludeUnknown, string Summary, bool IsSystem = false);
