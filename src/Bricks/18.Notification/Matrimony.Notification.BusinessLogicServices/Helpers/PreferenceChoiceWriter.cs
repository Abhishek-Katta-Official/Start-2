using Matrimony.Notification.BusinessLogicServices.Mappers;
using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Repositories;
using Matrimony.Notification.Domain.Rules;
using Matrimony.Notification.DTOs.Requests;

namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public sealed class PreferenceChoiceWriter(INotificationPreferenceRepository repository, EnabledChannelReader channels)
{
    public void Write(Guid userId, RecipientPreferences current, IReadOnlyList<NotificationPreferenceChange> changes)
    {
        var choices = changes.MapToChoices(DeliveryChannelRules.ListOffered(channels.Read()));
        foreach (var choice in choices) PreferenceRules.EnsureChangeable(choice.Category, choice.Channel, choice.IsEnabled);
        foreach (var choice in choices.Where(choice => choice.IsEnabled != current.IsEnabled(choice.Category, choice.Channel))) Store(userId, current, choice);
    }

    private void Store(Guid userId, RecipientPreferences current, PreferenceChoice choice)
    {
        var existing = current.Choices.FirstOrDefault(item => item.Category == choice.Category && item.Channel == choice.Channel);
        if (existing is null) repository.Add(NotificationPreference.Create(userId, choice.Category, choice.Channel, choice.IsEnabled));
        existing?.Choose(choice.IsEnabled);
    }
}
