namespace Matrimony.Profile.DTOs.Requests;

public sealed record ProfileFieldOverrideRequest(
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
    string? Pattern);
