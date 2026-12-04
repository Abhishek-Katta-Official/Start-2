using Matrimony.Integrations.Abstractions.Jobs;
using Matrimony.Search.BusinessLogicServices.Helpers;
using Matrimony.SharedKernel.Members;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Search.BusinessLogicServices.Services;

public sealed class SearchMemberEventSubscriber(IBackgroundJobScheduler scheduler) : IMemberEventSubscriber
{
    public const string JobName = "search.index-refresh.member";

    public Task HandleAsync(MemberEventEnvelope memberEvent, CancellationToken cancellationToken) =>
        scheduler.EnqueueAsync(JobName, (services, token) => services.GetRequiredService<CandidateProjectionBuilder>().RefreshAsync(memberEvent.MemberUserId, token), cancellationToken);
}
