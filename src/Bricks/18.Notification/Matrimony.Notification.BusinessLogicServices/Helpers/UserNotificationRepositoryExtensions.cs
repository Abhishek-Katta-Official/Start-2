using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Repositories;
using Matrimony.Notification.Domain.Rules;
using Matrimony.SharedKernel;

namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public static class UserNotificationRepositoryExtensions
{
    public static async Task<UserNotification> RequireForRecipientAsync(this IUserNotificationRepository notifications, Guid recipientUserId, Guid notificationId, CancellationToken cancellationToken) =>
        await notifications.FindForRecipientAsync(recipientUserId, notificationId, cancellationToken)
        ?? throw new BusinessRuleException(NotificationErrorCodes.NotFound, "This notification is no longer available.");
}
