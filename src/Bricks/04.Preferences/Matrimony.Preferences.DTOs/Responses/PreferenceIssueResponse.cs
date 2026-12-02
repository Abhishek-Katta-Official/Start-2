namespace Matrimony.Preferences.DTOs.Responses;

public sealed record PreferenceIssueResponse(string FieldCode, string Code, string Message, bool IsBlocking);
