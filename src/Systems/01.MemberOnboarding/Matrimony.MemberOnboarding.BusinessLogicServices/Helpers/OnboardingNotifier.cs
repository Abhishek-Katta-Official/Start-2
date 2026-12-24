using System.Globalization;
using Matrimony.Integrations.Abstractions.Notifications;
using Matrimony.MemberOnboarding.Domain.Entities;
using Matrimony.MemberOnboarding.Domain.Enums;
using Matrimony.SharedKernel.Extensions;
using Matrimony.SharedKernel.Notifications;

namespace Matrimony.MemberOnboarding.BusinessLogicServices.Helpers;

public sealed class OnboardingNotifier(INotificationRequestPublisher publisher)
{
    private const string OnboardingLink = "/onboarding";

    private static readonly OnboardingStatus[] NotifiedStatuses = [OnboardingStatus.UnderReview, OnboardingStatus.Approved, OnboardingStatus.Published, OnboardingStatus.ResubmissionRequired, OnboardingStatus.Suspended, OnboardingStatus.Cancelled];

    public async Task NotifyAsync(OnboardingCase onboarding, CancellationToken cancellationToken)
    {
        if (!NotifiedStatuses.Contains(onboarding.Status)) return;
        await publisher.PublishAsync(Describe(onboarding, ListEntries(onboarding)), cancellationToken);
    }

    private static List<OnboardingTransition> ListEntries(OnboardingCase onboarding) =>
        onboarding.Transitions.Where(transition => transition.ToStatus == onboarding.Status && transition.FromStatus != onboarding.Status).ToList();

    private static NotificationRequest Describe(OnboardingCase onboarding, List<OnboardingTransition> entries) =>
        new(NotificationSourceModules.Onboarding, IdentifyEntry(onboarding, entries.Count), onboarding.MemberUserId, NotificationTemplateCodes.OnboardingStatusChanged, ReadVariables(onboarding), OnboardingLink, null, null, null, entries.Max(transition => transition.OccurredOn));

    private static Guid IdentifyEntry(OnboardingCase onboarding, int occurrence) =>
        $"{NotificationTemplateCodes.OnboardingStatusChanged}:{onboarding.MemberUserId:N}:{onboarding.Status}:{occurrence}".ToDeterministicGuid();

    private static Dictionary<string, string> ReadVariables(OnboardingCase onboarding) => new()
    {
        ["status"] = onboarding.Status.ToString(),
        ["progress"] = onboarding.ProgressPercent.ToString(CultureInfo.InvariantCulture),
    };
}
