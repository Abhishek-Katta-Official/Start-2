namespace Matrimony.Profile.DTOs.Responses;

public sealed record ProfileFieldOverrideResponse(
    string FieldCode,
    string? Label,
    string? HelpText,
    string? Placeholder,
    int? DisplayOrder,
    bool? Visible,
    bool? Editable,
    bool? Required,
    bool? PubliclyVisible,
    bool? Searchable,
    decimal? MinValue,
    decimal? MaxValue,
    int? MinLength,
    int? MaxLength,
    string? Pattern,
    string? UpdatedBy,
    DateTimeOffset? UpdatedOn);
