namespace Matrimony.Member.DTOs.Responses;

public sealed record MemberFieldConfigurationResponse(string PropertyName, string Label, string ControlType, bool Visible, bool Editable, bool Required, string? Placeholder, string? HelpText, string? OptionsSource, int DisplayOrder, string? PermissionCode, bool IsProtected);
