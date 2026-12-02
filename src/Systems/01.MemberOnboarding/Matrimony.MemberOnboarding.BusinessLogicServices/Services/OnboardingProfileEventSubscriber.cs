using Matrimony.MemberOnboarding.BusinessLogicServices.Interfaces;
using Matrimony.SharedKernel.Profiles;

namespace Matrimony.MemberOnboarding.BusinessLogicServices.Services;

public sealed class OnboardingProfileEventSubscriber(IOnboardingService onboarding) : IProfileEventSubscriber
{
    public Task HandleAsync(ProfileEventEnvelope profileEvent, CancellationToken cancellationToken) =>
        onboarding.RefreshAsync(profileEvent.OwnerUserId, cancellationToken);
}
