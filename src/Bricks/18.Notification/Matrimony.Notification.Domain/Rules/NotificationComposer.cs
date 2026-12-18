using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Enums;

namespace Matrimony.Notification.Domain.Rules;

public static class NotificationComposer
{
    public static ComposedNotification Compose(NotificationTypeDefinition definition, IReadOnlyList<DeliveryChannel> channels, IReadOnlyCollection<NotificationTemplate> templates, string locale, IReadOnlyDictionary<string, string> variables)
    {
        var inApp = TemplateSelector.SelectPublished(templates, DeliveryChannel.InApp, locale) is { } template ? Render(template, variables) : RenderFallback(definition, variables);
        var deliveries = channels.Select(channel => channel == DeliveryChannel.InApp ? new ComposedDelivery(channel, inApp, null) : ComposeExternal(channel, templates, locale, variables)).ToList();
        return new ComposedNotification(inApp, deliveries);
    }

    private static ComposedDelivery ComposeExternal(DeliveryChannel channel, IReadOnlyCollection<NotificationTemplate> templates, string locale, IReadOnlyDictionary<string, string> variables) =>
        TemplateSelector.SelectPublished(templates, channel, locale) is { } template
            ? new ComposedDelivery(channel, Render(template, variables), null)
            : new ComposedDelivery(channel, null, NotificationOutcomeCodes.TemplateNotPublished);

    private static ComposedContent Render(NotificationTemplate template, IReadOnlyDictionary<string, string> variables)
    {
        var rendered = TemplateRenderer.Render(template.Channel, template.ToText(), variables);
        return new ComposedContent(template.TemplateCode, template.Version, rendered.Subject, rendered.Body);
    }

    private static ComposedContent RenderFallback(NotificationTypeDefinition definition, IReadOnlyDictionary<string, string> variables)
    {
        var rendered = TemplateRenderer.Render(DeliveryChannel.InApp, NotificationWordingCatalogue.Require(definition.Code).ToInAppText(definition.AllowedVariables), variables);
        return new ComposedContent(definition.Code, null, rendered.Subject, rendered.Body);
    }
}
