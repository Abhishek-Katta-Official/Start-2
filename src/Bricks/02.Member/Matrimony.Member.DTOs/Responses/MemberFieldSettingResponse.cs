namespace Matrimony.Member.DTOs.Responses;

public sealed record MemberFieldSettingResponse(string Scope, Guid? ScopeId, string PropertyName, string? Label, string? HelpText, string? Placeholder, int? DisplayOrder, bool? Visible, bool? Editable, bool? Required);
