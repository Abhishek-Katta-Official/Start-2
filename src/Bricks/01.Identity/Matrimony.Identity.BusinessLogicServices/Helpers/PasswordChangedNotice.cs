using Matrimony.Identity.Domain.Entities;
using Matrimony.Integrations.Abstractions.Notifications;
using Matrimony.SharedKernel.Extensions;
using Matrimony.SharedKernel.Notifications;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public static class PasswordChangedNotice
{
    private const string AccountLink = "/account";

    public static NotificationRequest For(UserAccount user, DateTimeOffset changedOn) =>
        new(NotificationSourceModules.Identity, IdentifyChange(user.Id, changedOn), user.Id, NotificationTemplateCodes.PasswordChanged, new Dictionary<string, string>(), AccountLink, null, null, null, changedOn);

    private static Guid IdentifyChange(Guid userId, DateTimeOffset changedOn) =>
        $"{NotificationTemplateCodes.PasswordChanged}:{userId:N}:{changedOn.UtcTicks}".ToDeterministicGuid();
}
