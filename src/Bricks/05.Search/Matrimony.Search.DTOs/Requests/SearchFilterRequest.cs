namespace Matrimony.Search.DTOs.Requests;

public sealed record SearchFilterRequest(string FieldCode, string? Operator = null, IReadOnlyList<string>? Values = null, decimal? From = null, decimal? To = null, bool? IncludeUnknown = null);
