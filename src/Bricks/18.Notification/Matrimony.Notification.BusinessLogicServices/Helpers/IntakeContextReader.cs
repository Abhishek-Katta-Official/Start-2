using Matrimony.Notification.BusinessLogicServices.Mappers;
using Matrimony.Notification.Domain.Rules;
using Matrimony.SharedKernel.Notifications;

namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public sealed class IntakeContextReader(RecipientPreferenceReader preferences, EnabledChannelReader channels)
{
    public async Task<IntakeContext> ReadAsync(NotificationRequest request, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var payloadJson = request.MapToPayloadJson();
        var definition = NotificationRequestRules.EnsureAcceptable(request, payloadJson);
        var recipient = await preferences.ReadAsync(request.RecipientUserId, cancellationToken);
        return new IntakeContext(request, definition, payloadJson, recipient.Setting.ReadQuietHours(), DeliveryChannelRules.Resolve(definition, channels.Read(), recipient), now);
    }
}
