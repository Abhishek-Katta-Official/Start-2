using Matrimony.Integrations.Abstractions.Jobs;
using Matrimony.SharedKernel.Members;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Services;

public sealed class PrivacySafetyMemberEventSubscriber(IBackgroundJobScheduler scheduler) : IMemberEventSubscriber
{
    public Task HandleAsync(MemberEventEnvelope memberEvent, CancellationToken cancellationToken) =>
        memberEvent.EventType == MemberEventTypes.MemberCreated
            ? scheduler.EnqueueAsync(RegistrationConsentImportRunner.JobName, (services, token) => RegistrationConsentImportRunner.ImportFromEventAsync(services, memberEvent, token), cancellationToken)
            : Task.CompletedTask;
}
