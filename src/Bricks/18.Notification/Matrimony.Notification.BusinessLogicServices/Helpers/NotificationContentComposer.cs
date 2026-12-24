using Matrimony.Notification.BusinessLogicServices.Options;
using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Repositories;
using Matrimony.Notification.Domain.Rules;
using Microsoft.Extensions.Options;

namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public sealed class NotificationContentComposer(INotificationTemplateRepository templates, IOptions<NotificationOptions> options)
{
    public async Task<ComposedNotification> ComposeAsync(ContentRequest content, IReadOnlyList<DeliveryChannel> channels, CancellationToken cancellationToken) =>
        NotificationComposer.Compose(content, channels, await templates.ListPublishedAsync(content.TemplateCode, cancellationToken), options.Value.DefaultLocale);
}
