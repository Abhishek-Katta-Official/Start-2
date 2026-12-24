using Matrimony.Integrations.Abstractions.Jobs;
using Matrimony.SharedKernel.Profiles;

namespace Matrimony.Search.BusinessLogicServices.Services;

public sealed class SearchProfileEventSubscriber(IBackgroundJobScheduler scheduler) : IProfileEventSubscriber
{
    public const string JobName = "search.index-refresh.profile";

    public Task HandleAsync(ProfileEventEnvelope profileEvent, CancellationToken cancellationToken) =>
        scheduler.EnqueueAsync(JobName, (services, token) => CandidateRefreshJob.RunAsync(services, profileEvent.OwnerUserId, token), cancellationToken);
}
