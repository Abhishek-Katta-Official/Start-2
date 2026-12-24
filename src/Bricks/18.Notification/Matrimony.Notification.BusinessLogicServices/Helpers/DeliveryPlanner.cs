using Matrimony.Notification.Domain.Repositories;
using Matrimony.Notification.Domain.Rules;

namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public sealed class DeliveryPlanner(IUserNotificationRepository notifications)
{
    public async Task<DeliveryPlan> PlanAsync(IntakeContext context, CancellationToken cancellationToken) =>
        new(context.QuietHours, await IsCappedAsync(context, cancellationToken), context.Now);

    private async Task<bool> IsCappedAsync(IntakeContext context, CancellationToken cancellationToken) =>
        context.Definition.ExternalCap is { } cap
        && context.Channels.Any(DeliveryChannelRules.IsExternal)
        && cap.IsReached(await notifications.CountExternalSendsSinceAsync(
            context.Request.RecipientUserId,
            context.Definition.Code,
            cap.IsPerGroup ? context.GroupKey : null,
            cap.WindowStart(context.Now),
            cancellationToken));
}
