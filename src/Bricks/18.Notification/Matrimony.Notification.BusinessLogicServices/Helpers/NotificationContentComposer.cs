using Matrimony.Notification.BusinessLogicServices.Options;
using Matrimony.Notification.Domain.Repositories;
using Matrimony.Notification.Domain.Rules;
using Matrimony.SharedKernel.Notifications;
using Microsoft.Extensions.Options;

namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public sealed class NotificationContentComposer(INotificationTemplateRepository templates, EnabledChannelReader channels, RecipientPreferenceReader preferences, IOptions<NotificationOptions> options)
{
    public async Task<ComposedNotification> ComposeAsync(NotificationTypeDefinition definition, NotificationRequest request, CancellationToken cancellationToken) =>
        NotificationComposer.Compose(
            definition,
            DeliveryChannelRules.Resolve(definition, channels.Read(), await preferences.ReadAsync(request.RecipientUserId, cancellationToken)),
            await templates.ListPublishedAsync(definition.Code, cancellationToken),
            options.Value.DefaultLocale,
            request.Variables);
}
