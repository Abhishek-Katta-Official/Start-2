using Matrimony.MemberOnboarding.BusinessLogicServices.Interfaces;
using Matrimony.SharedKernel.Preferences;

namespace Matrimony.MemberOnboarding.BusinessLogicServices.Services;

public sealed class OnboardingPreferenceEventSubscriber(IOnboardingService onboarding) : IPreferenceEventSubscriber
{
    public Task HandleAsync(PreferenceEventEnvelope preferenceEvent, CancellationToken cancellationToken) =>
        preferenceEvent.OwnerUserId == Guid.Empty ? Task.CompletedTask : onboarding.RefreshAsync(preferenceEvent.OwnerUserId, cancellationToken);
}
