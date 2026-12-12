namespace Matrimony.Search.DTOs.Responses;

public sealed record SearchFieldResponse(string Code, string Section, string Label, string? HelpText, string DataType, IReadOnlyList<string> Operators, string DefaultOperator, IReadOnlyList<string>? Options, decimal? MinValue, decimal? MaxValue, int DisplayOrder, bool IsEnabled, bool IsVisible, bool IsAdvanced, bool IsSensitive, bool IsStaffOnly, bool RequiresUpgrade, bool HasSuggestions, bool IsLocked = false, IReadOnlyList<string>? LockedValues = null);
