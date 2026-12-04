namespace Matrimony.Search.DTOs.Requests;

public sealed record SearchFieldOverrideRequest(string FieldCode, string? Label = null, string? HelpText = null, int? DisplayOrder = null, bool? Visible = null, bool? Enabled = null, IReadOnlyList<string>? Operators = null, decimal? MinValue = null, decimal? MaxValue = null);
