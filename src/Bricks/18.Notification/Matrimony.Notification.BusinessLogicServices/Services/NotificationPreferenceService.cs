using Matrimony.Notification.BusinessLogicServices.Helpers;
using Matrimony.Notification.BusinessLogicServices.Interfaces;
using Matrimony.Notification.BusinessLogicServices.Mappers;
using Matrimony.Notification.Domain.Rules;
using Matrimony.Notification.DTOs.Requests;
using Matrimony.Notification.DTOs.Responses;

namespace Matrimony.Notification.BusinessLogicServices.Services;

public sealed class NotificationPreferenceService(RecipientPreferenceReader reader, PreferenceChanger changer, PreferenceCommitter committer, EnabledChannelReader channels) : INotificationPreferenceService
{
    public async Task<NotificationPreferencesResponse> ReadMineAsync(Guid userId, CancellationToken cancellationToken) =>
        (await reader.ReadAsync(userId, cancellationToken)).MapToResponse(DeliveryChannelRules.ListOffered(channels.Read()));

    public async Task<NotificationPreferencesResponse> UpdateMineAsync(Guid userId, UpdateNotificationPreferencesRequest request, CancellationToken cancellationToken)
    {
        await changer.ChangeAsync(userId, request, cancellationToken);
        await committer.CommitAsync(cancellationToken);
        return await ReadMineAsync(userId, cancellationToken);
    }
}
