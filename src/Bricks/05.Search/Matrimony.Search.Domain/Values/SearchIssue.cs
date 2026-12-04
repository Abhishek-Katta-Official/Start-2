namespace Matrimony.Search.Domain.Values;

public sealed record SearchIssue(string FieldCode, string Code, string Message)
{
    public string Describe() => $"{FieldCode}: {Message}";
}
