namespace Matrimony.SharedKernel;

public sealed class BusinessRuleException(string code, string message, IReadOnlyList<string>? details = null)
    : Exception(message)
{
    public string Code { get; } = code;

    public IReadOnlyList<string> Details { get; } = details ?? [];
}
