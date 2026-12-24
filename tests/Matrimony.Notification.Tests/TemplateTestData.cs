using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Rules;

namespace Matrimony.Notification.Tests;

public static class TemplateTestData
{
    public static NotificationTemplate Published(string code, DeliveryChannel channel, int version = 1, string locale = NotificationTemplate.DefaultLocale)
    {
        var template = Draft(code, channel, version, locale);
        template.Publish(NotificationTestData.Now);
        return template;
    }

    public static NotificationTemplate PublishedGroup(string code, DeliveryChannel channel)
    {
        var groupedCode = NotificationTypeCatalogue.Find(code)!.GroupedTemplateCode;
        var template = NotificationTemplate.CreateDraft(groupedCode, channel, NotificationTemplate.DefaultLocale, 1, NotificationWordingCatalogue.Require(groupedCode).ToPushText(ContentRequest.GroupedVariables));
        template.Publish(NotificationTestData.Now);
        return template;
    }

    public static NotificationTemplate Draft(string code, DeliveryChannel channel, int version = 1, string locale = NotificationTemplate.DefaultLocale) =>
        NotificationTemplate.CreateDraft(code, channel, locale, version, TextFor(code, channel));

    public static TemplateText TextFor(string code, DeliveryChannel channel)
    {
        var definition = NotificationTypeCatalogue.Find(code)!;
        var wording = NotificationWordingCatalogue.Require(code);
        return channel switch
        {
            DeliveryChannel.InApp => wording.ToInAppText(definition.AllowedVariables),
            DeliveryChannel.Email => wording.ToEmailText(definition.AllowedVariables),
            DeliveryChannel.Sms => wording.ToSmsText(definition.AllowedVariables),
            _ => wording.ToPushText(definition.AllowedVariables),
        };
    }
}
