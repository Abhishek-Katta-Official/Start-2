using Matrimony.Notification.BusinessLogicServices.Mappers;
using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Repositories;
using Matrimony.Notification.Domain.Rules;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Notifications;

namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public sealed class NotificationRecorder(IntakeContextReader contexts, NotificationBuilder builder, IUserNotificationRepository notifications, INotificationOutboxRepository outbox, TimeProvider timeProvider)
{
    public async Task<NotificationInboxEntry> RecordAsync(Guid eventId, NotificationRequest request, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        try
        {
            var context = await contexts.ReadAsync(request, now, cancellationToken);
            return await FindOpenGroupAsync(context, cancellationToken) is { } group
                ? NotificationInboxEntry.Merged(eventId, request, await MergeAsync(group, context, cancellationToken), now)
                : NotificationInboxEntry.Processed(eventId, request, await AddAsync(context, cancellationToken), now);
        }
        catch (BusinessRuleException exception) when (NotificationOutcomeCodes.IsRejection(exception.Code))
        {
            return NotificationInboxEntry.Rejected(eventId, request, exception.Code, now);
        }
    }

    private async Task<UserNotification?> FindOpenGroupAsync(IntakeContext context, CancellationToken cancellationToken) =>
        context.OpenGroupKey is { } groupKey ? await notifications.FindOpenGroupAsync(context.Request.RecipientUserId, context.Definition.Code, groupKey, cancellationToken) : null;

    private async Task<Guid> AddAsync(IntakeContext context, CancellationToken cancellationToken)
    {
        var notification = await builder.BuildAsync(context, cancellationToken);
        notifications.Add(notification);
        return Announce(notification, context.Now);
    }

    private async Task<Guid> MergeAsync(UserNotification group, IntakeContext context, CancellationToken cancellationToken)
    {
        await builder.MergeAsync(group, context, cancellationToken);
        return Announce(group, context.Now);
    }

    private Guid Announce(UserNotification notification, DateTimeOffset now)
    {
        outbox.Add(NotificationOutboxMessage.Create(NotificationEventTypes.NotificationCreated, notification, notification.MapToCreatedPayload(), now));
        return notification.Id;
    }
}
