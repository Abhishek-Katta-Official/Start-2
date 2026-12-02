namespace Matrimony.Member.Domain.Values;

public sealed record MemberFieldDefinition(
    string PropertyName,
    string Label,
    string ControlType,
    bool Visible,
    bool Editable,
    bool Required,
    int DisplayOrder,
    string? OptionsSource = null,
    string? PermissionCode = null,
    string? HelpText = null,
    string? Placeholder = null,
    bool IsProtected = false);
