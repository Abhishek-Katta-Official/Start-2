using Matrimony.Integrations.Abstractions.Jobs;
using Matrimony.SharedKernel.Members;
using Matrimony.Shortlist.BusinessLogicServices.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Shortlist.BusinessLogicServices.Services;

public sealed class ShortlistMemberEventSubscriber(IBackgroundJobScheduler scheduler) : IMemberEventSubscriber
{
    public const string JobName = "shortlist.forget-member";

    public Task HandleAsync(MemberEventEnvelope memberEvent, CancellationToken cancellationToken) =>
        memberEvent.EventType == MemberEventTypes.MemberDeletionRequested
            ? scheduler.EnqueueAsync(JobName, (services, token) => services.GetRequiredService<IShortlistMaintenanceService>().ForgetMemberAsync(memberEvent.MemberUserId, token), cancellationToken)
            : Task.CompletedTask;
}
