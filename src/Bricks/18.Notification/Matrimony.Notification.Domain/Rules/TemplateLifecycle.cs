using Matrimony.Notification.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Notification.Domain.Rules;

public static class TemplateLifecycle
{
    public static void EnsureEditable(NotificationTemplateStatus status)
    {
        if (status != NotificationTemplateStatus.Draft) throw new BusinessRuleException(NotificationOutcomeCodes.TemplateImmutable, "A published or retired template never changes; create a new version.");
    }

    public static NotificationTemplateStatus Publish(NotificationTemplateStatus status) =>
        status == NotificationTemplateStatus.Draft ? NotificationTemplateStatus.Published : throw new BusinessRuleException(NotificationOutcomeCodes.TemplateImmutable, "Only a draft template can be published.");

    public static NotificationTemplateStatus Retire(NotificationTemplateStatus status) =>
        status == NotificationTemplateStatus.Published ? NotificationTemplateStatus.Retired : throw new BusinessRuleException(NotificationOutcomeCodes.TemplateImmutable, "Only a published template can be retired.");
}
