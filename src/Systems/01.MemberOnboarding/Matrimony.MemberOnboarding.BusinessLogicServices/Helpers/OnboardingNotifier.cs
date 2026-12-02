using Matrimony.Integrations.Abstractions.Notifications;
using Matrimony.MemberOnboarding.Domain.Entities;
using Matrimony.MemberOnboarding.Domain.Enums;

namespace Matrimony.MemberOnboarding.BusinessLogicServices.Helpers;

public sealed class OnboardingNotifier(INotificationDispatcher dispatcher)
{
    private static readonly OnboardingStatus[] NotifiedStatuses = [OnboardingStatus.UnderReview, OnboardingStatus.Approved, OnboardingStatus.Published, OnboardingStatus.ResubmissionRequired, OnboardingStatus.Suspended, OnboardingStatus.Cancelled];

    public async Task NotifyAsync(OnboardingCase onboarding, CancellationToken cancellationToken)
    {
        if (!NotifiedStatuses.Contains(onboarding.Status)) return;
        await dispatcher.DispatchAsync(new NotificationMessage(NotificationChannelKind.InApp, onboarding.MemberUserId.ToString(), NotificationTemplateCodes.OnboardingStatusChanged, new Dictionary<string, string> { ["status"] = onboarding.Status.ToString(), ["progress"] = onboarding.ProgressPercent.ToString() }), cancellationToken);
    }
}
