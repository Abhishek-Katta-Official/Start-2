using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.Domain.Values;
using Matrimony.Integrations.Abstractions.Notifications;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public sealed class ChallengeDelivery(IOtpDelivery sms, INotificationDispatcher dispatcher)
{
    public Task SendAsync(NormalizedContact destination, ChallengePurpose purpose, string code, TimeSpan validity, CancellationToken cancellationToken) =>
        destination.Type == ContactType.Phone
            ? sms.SendAsync(destination.Value, code, validity, cancellationToken)
            : dispatcher.DispatchAsync(new NotificationMessage(
                NotificationChannelKind.Email,
                destination.Value,
                purpose == ChallengePurpose.PasswordReset ? NotificationTemplateCodes.PasswordReset : NotificationTemplateCodes.ContactVerification,
                new Dictionary<string, string> { ["code"] = code, ["validMinutes"] = ((int)validity.TotalMinutes).ToString() }), cancellationToken);
}
