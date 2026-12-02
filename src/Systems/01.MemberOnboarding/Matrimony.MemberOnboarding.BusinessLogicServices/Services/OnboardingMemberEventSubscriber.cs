using Matrimony.MemberOnboarding.BusinessLogicServices.Interfaces;
using Matrimony.SharedKernel.Members;

namespace Matrimony.MemberOnboarding.BusinessLogicServices.Services;

public sealed class OnboardingMemberEventSubscriber(IOnboardingService onboarding) : IMemberEventSubscriber
{
    public Task HandleAsync(MemberEventEnvelope memberEvent, CancellationToken cancellationToken) =>
        onboarding.RefreshAsync(memberEvent.MemberUserId, cancellationToken);
}
