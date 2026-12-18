using Matrimony.Integrations.Abstractions.Realtime;
using Matrimony.Integrations.SignalR.Hubs;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;

namespace Matrimony.Integrations.SignalR.Publishing;

public sealed class SignalRRealtimePublisher(IHubContext<RealtimeHub> hub, ILogger<SignalRRealtimePublisher> logger) : IRealtimePublisher
{
    public Task PublishToUserAsync(Guid userId, RealtimeMessage message, CancellationToken cancellationToken) =>
        PublishToUsersAsync([userId], message, cancellationToken);

    public Task PublishToUsersAsync(IReadOnlyCollection<Guid> userIds, RealtimeMessage message, CancellationToken cancellationToken)
    {
        var envelope = message.MapToEnvelope();
        var groups = userIds.Where(userId => userId != Guid.Empty).Distinct().Select(RealtimeGroups.ForUser).ToList();
        return groups.Count == 0 ? Task.CompletedTask : SendAsync(groups, envelope, cancellationToken);
    }

    private async Task SendAsync(IReadOnlyList<string> groups, RealtimeEnvelope envelope, CancellationToken cancellationToken)
    {
        try
        {
            await hub.Clients.Groups(groups).SendAsync(RealtimeHubRoute.ClientMethod, envelope, cancellationToken);
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning(exception, "Realtime message {Topic} to {RecipientCount} users was not sent", envelope.Topic, groups.Count);
        }
    }
}
