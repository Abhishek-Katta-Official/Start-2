using Matrimony.Integrations.Abstractions.Jobs;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Verification.BusinessLogicServices.Services;

public sealed class VerificationMemberEventSubscriber(IBackgroundJobScheduler scheduler) : IMemberEventSubscriber
{
    public Task HandleAsync(MemberEventEnvelope memberEvent, CancellationToken cancellationToken) =>
        memberEvent.EventType == MemberEventTypes.MemberDeletionRequested
            ? scheduler.EnqueueAsync(VerificationMemberForgetter.JobName, (services, token) => VerificationMemberForgetter.ForgetAsync(services, memberEvent.MemberUserId, token), cancellationToken)
            : Task.CompletedTask;
}
