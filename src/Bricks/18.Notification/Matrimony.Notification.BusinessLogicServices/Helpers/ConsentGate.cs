using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Rules;
using Matrimony.SharedKernel.Safety;
using Microsoft.Extensions.Logging;

namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public sealed class ConsentGate(IConsentReader consents, ILogger<ConsentGate> logger)
{
    public async Task<bool> IsOpenAsync(Guid userId, NotificationCategory category, DeliveryChannel channel, CancellationToken cancellationToken) =>
        ConsentRequirement.FindPurpose(category, channel) is not { } purpose || await HasConsentAsync(userId, purpose, cancellationToken);

    private async Task<bool> HasConsentAsync(Guid userId, string purpose, CancellationToken cancellationToken)
    {
        try
        {
            return await consents.HasActiveConsentAsync(userId, purpose, cancellationToken);
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning(exception, "Consent {Purpose} could not be read, so the notification is suppressed", purpose);
            return false;
        }
    }
}
