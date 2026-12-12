using Matrimony.Integrations.Abstractions.Jobs;
using Matrimony.SharedKernel.Safety;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Search.BusinessLogicServices.Services;

public sealed class SearchPrivacySafetySubscriber(IBackgroundJobScheduler scheduler) : IPrivacySafetyEventSubscriber
{
    public const string JobName = "search.activity-refresh.privacy";

    public Task HandleAsync(PrivacySafetyEventEnvelope safetyEvent, CancellationToken cancellationToken) =>
        safetyEvent.EventType != PrivacySafetyEventTypes.PrivacyPreferencesChanged
            ? Task.CompletedTask
            : scheduler.EnqueueAsync(JobName, (services, token) => services.GetRequiredService<SearchActivityRefresher>().RefreshAsync([safetyEvent.SubjectUserId], token), cancellationToken);
}
