using Matrimony.Notification.BusinessLogicServices.Mappers;
using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Repositories;
using Matrimony.Notification.Domain.Rules;
using Matrimony.Notification.DTOs.Requests;

namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public sealed class PreferenceChanger(INotificationPreferenceRepository repository, RecipientPreferenceReader reader, PreferenceChoiceWriter choices, INotificationOutboxRepository outbox, TimeProvider timeProvider)
{
    public async Task ChangeAsync(Guid userId, UpdateNotificationPreferencesRequest request, CancellationToken cancellationToken)
    {
        var current = await reader.ReadAsync(userId, cancellationToken);
        PreferenceRules.EnsureVersion(current.Setting.Version, request.ExpectedVersion);
        choices.Write(userId, current, request.Preferences ?? []);
        if (request.QuietHours is not null) current.Setting.ChooseQuietHours(request.QuietHours.MapToQuietHours());
        Advance(current.Setting);
    }

    private void Advance(NotificationRecipientSetting setting)
    {
        if (setting.Version == 0) repository.Add(setting);
        setting.AdvanceVersion();
        outbox.Add(NotificationOutboxMessage.CreateForUser(NotificationEventTypes.NotificationPreferencesChanged, setting.UserId, setting.MapToPreferencesChangedPayload(), timeProvider.GetUtcNow()));
    }
}
