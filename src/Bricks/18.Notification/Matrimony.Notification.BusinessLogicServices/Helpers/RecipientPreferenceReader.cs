using Matrimony.Notification.BusinessLogicServices.Mappers;
using Matrimony.Notification.BusinessLogicServices.Options;
using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Repositories;
using Matrimony.Notification.Domain.Rules;
using Microsoft.Extensions.Options;

namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public sealed class RecipientPreferenceReader(INotificationPreferenceRepository preferences, IOptions<NotificationOptions> options)
{
    public async Task<RecipientPreferences> ReadAsync(Guid userId, CancellationToken cancellationToken) =>
        new(
            await preferences.FindSettingAsync(userId, cancellationToken) ?? NotificationRecipientSetting.CreateDefault(userId, options.Value.MapToDefaultQuietHours()),
            await preferences.ListByUserAsync(userId, cancellationToken));
}
