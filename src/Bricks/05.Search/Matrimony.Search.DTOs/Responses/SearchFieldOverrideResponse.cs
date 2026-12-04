namespace Matrimony.Search.DTOs.Responses;

public sealed record SearchFieldOverrideResponse(string FieldCode, string? Label, string? HelpText, int? DisplayOrder, bool? Visible, bool? Enabled, IReadOnlyList<string> Operators, decimal? MinValue, decimal? MaxValue);
