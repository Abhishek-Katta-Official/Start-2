using Matrimony.Integrations.Abstractions.Jobs;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Search.BusinessLogicServices.Services;

public sealed class SearchMemberEventSubscriber(IBackgroundJobScheduler scheduler) : IMemberEventSubscriber
{
    public const string JobName = "search.index-refresh.member";

    public Task HandleAsync(MemberEventEnvelope memberEvent, CancellationToken cancellationToken) =>
        scheduler.EnqueueAsync(JobName, (services, token) => CandidateRefreshJob.RunAsync(services, memberEvent.MemberUserId, token), cancellationToken);
}
