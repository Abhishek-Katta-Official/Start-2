namespace Matrimony.Notification.Domain.Rules;

public sealed record TemplateText(string? Subject, string Body, IReadOnlyList<string> AllowedVariables);
