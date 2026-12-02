namespace Matrimony.Member.DTOs.Requests;

public sealed record FieldSettingRequest(string PropertyName, string? Label, string? HelpText, string? Placeholder, int? DisplayOrder, bool? Visible, bool? Editable, bool? Required);
