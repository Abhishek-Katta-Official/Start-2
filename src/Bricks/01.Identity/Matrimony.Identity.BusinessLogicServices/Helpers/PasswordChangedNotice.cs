using Matrimony.Identity.Domain.Entities;
using Matrimony.Integrations.Abstractions.Notifications;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public static class PasswordChangedNotice
{
    public static NotificationMessage For(UserAccount user) =>
        new(user.Email is null ? NotificationChannelKind.Sms : NotificationChannelKind.Email, user.Email ?? user.PhoneNumber ?? user.Id.ToString(), NotificationTemplateCodes.PasswordChanged, new Dictionary<string, string>());
}
