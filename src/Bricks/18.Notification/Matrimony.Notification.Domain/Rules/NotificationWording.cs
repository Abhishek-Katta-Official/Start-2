namespace Matrimony.Notification.Domain.Rules;

public sealed record NotificationWording(string Code, string Title, string Body, string? PersonalBody = null)
{
    public TemplateText ToInAppText(IReadOnlyList<string> allowedVariables) => new(Title, PersonalBody ?? Body, allowedVariables);

    public TemplateText ToEmailText(IReadOnlyList<string> allowedVariables) => new(Title, $"<p>{Body}</p>", allowedVariables);

    public TemplateText ToSmsText(IReadOnlyList<string> allowedVariables) => new(null, Body, allowedVariables);

    public TemplateText ToPushText(IReadOnlyList<string> allowedVariables) => new(Title, Body, allowedVariables);
}
