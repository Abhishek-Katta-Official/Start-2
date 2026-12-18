using Matrimony.SharedKernel.Extensions;
using Matrimony.SharedKernel.Notifications;

namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public static class NotificationRequestExtensions
{
    public static Guid ToEventId(this NotificationRequest request) =>
        $"{request.SourceModule}:{request.SourceEventId:N}:{request.RecipientUserId:N}:{request.TypeCode}".ToDeterministicGuid();
}
