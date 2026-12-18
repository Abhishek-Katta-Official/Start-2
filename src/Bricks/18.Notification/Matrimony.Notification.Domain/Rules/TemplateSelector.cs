using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Enums;

namespace Matrimony.Notification.Domain.Rules;

public static class TemplateSelector
{
    public static NotificationTemplate? SelectPublished(IEnumerable<NotificationTemplate> templates, DeliveryChannel channel, string locale) =>
        templates
            .Where(template => template.Status == NotificationTemplateStatus.Published && template.Channel == channel)
            .Where(template => template.Locale == locale || template.Locale == NotificationTemplate.DefaultLocale)
            .OrderBy(template => template.Locale == locale ? 0 : 1)
            .ThenByDescending(template => template.Version)
            .FirstOrDefault();
}
