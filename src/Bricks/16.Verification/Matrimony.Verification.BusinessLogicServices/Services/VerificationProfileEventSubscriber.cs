using Matrimony.Integrations.Abstractions.Jobs;
using Matrimony.SharedKernel.Profiles;

namespace Matrimony.Verification.BusinessLogicServices.Services;

public sealed class VerificationProfileEventSubscriber(IBackgroundJobScheduler scheduler) : IProfileEventSubscriber
{
    private static readonly IReadOnlySet<string> Watched = new HashSet<string> { ProfileEventTypes.ProfileSectionUpdated, ProfileEventTypes.ProfileVersionRestored };

    public Task HandleAsync(ProfileEventEnvelope profileEvent, CancellationToken cancellationToken) =>
        Watched.Contains(profileEvent.EventType)
            ? scheduler.EnqueueAsync(VerificationClaimWatcher.JobName, (services, token) => VerificationClaimWatcher.CheckAsync(services, profileEvent.OwnerUserId, token), cancellationToken)
            : Task.CompletedTask;
}
