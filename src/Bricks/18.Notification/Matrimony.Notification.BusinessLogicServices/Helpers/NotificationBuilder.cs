using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Repositories;
using Matrimony.Notification.Domain.Rules;

namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public sealed class NotificationBuilder(INotificationNumberSequence numbers, NotificationContentComposer composer, DeliveryPlanner planner)
{
    public async Task<UserNotification> BuildAsync(IntakeContext context, CancellationToken cancellationToken)
    {
        var composed = await composer.ComposeAsync(ContentRequest.ForOne(context.Definition, context.Request.Variables), context.Channels, cancellationToken);
        var notification = UserNotification.Create(await numbers.NextAsync(cancellationToken), context.Request, context.Definition, context.PayloadJson, composed.InApp, context.Now);
        notification.AddDeliveries(composed.Deliveries, await planner.PlanAsync(context, cancellationToken));
        return notification;
    }

    public async Task MergeAsync(UserNotification group, IntakeContext context, CancellationToken cancellationToken)
    {
        var composed = await composer.ComposeAsync(ContentRequest.ForGroup(context.Definition, group.GroupCount + 1), context.Channels, cancellationToken);
        group.MergeOccurrence(composed, context.Request.DeepLink, await planner.PlanAsync(context, cancellationToken));
    }
}
