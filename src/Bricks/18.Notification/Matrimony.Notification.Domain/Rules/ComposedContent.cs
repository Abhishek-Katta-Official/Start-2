namespace Matrimony.Notification.Domain.Rules;

public sealed record ComposedContent(string TemplateCode, int? TemplateVersion, string? Subject, string Body);
