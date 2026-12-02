namespace Matrimony.Preferences.Domain.Values;

public sealed record PreferenceIssue(string FieldCode, string Code, string Message, bool IsBlocking = true)
{
    public string Describe() => $"{FieldCode}: {Message}";
}
