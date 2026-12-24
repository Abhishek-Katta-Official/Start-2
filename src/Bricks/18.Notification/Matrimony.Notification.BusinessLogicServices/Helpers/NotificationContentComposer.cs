using Matrimony.Notification.BusinessLogicServices.Options;
using Matrimony.Notification.Domain.Repositories;
using Matrimony.Notification.Domain.Rules;
using Microsoft.Extensions.Options;

namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public sealed class NotificationContentComposer(INotificationTemplateRepository templates, IOptions<NotificationOptions> options)
{
    public async Task<ComposedNotification> ComposeAsync(IntakeContext context, CancellationToken cancellationToken) =>
        NotificationComposer.Compose(
            context.Definition,
            context.Channels,
            await templates.ListPublishedAsync(context.Definition.Code, cancellationToken),
            options.Value.DefaultLocale,
            context.Request.Variables);
}
