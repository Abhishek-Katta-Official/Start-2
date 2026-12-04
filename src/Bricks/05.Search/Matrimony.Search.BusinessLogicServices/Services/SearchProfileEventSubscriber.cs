using Matrimony.Integrations.Abstractions.Jobs;
using Matrimony.Search.BusinessLogicServices.Helpers;
using Matrimony.SharedKernel.Profiles;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Search.BusinessLogicServices.Services;

public sealed class SearchProfileEventSubscriber(IBackgroundJobScheduler scheduler) : IProfileEventSubscriber
{
    public const string JobName = "search.index-refresh.profile";

    public Task HandleAsync(ProfileEventEnvelope profileEvent, CancellationToken cancellationToken) =>
        scheduler.EnqueueAsync(JobName, (services, token) => services.GetRequiredService<CandidateProjectionBuilder>().RefreshAsync(profileEvent.OwnerUserId, token), cancellationToken);
}
