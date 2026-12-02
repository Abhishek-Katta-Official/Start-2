using Matrimony.MemberOnboarding.Domain.Entities;
using Matrimony.MemberOnboarding.Domain.Rules;
using Matrimony.MemberOnboarding.Domain.Values;

namespace Matrimony.MemberOnboarding.BusinessLogicServices.Helpers;

public sealed class OnboardingRefresher(OnboardingFactsReader facts, OnboardingNotifier notifier, TimeProvider timeProvider)
{
    public async Task<OnboardingFacts> RefreshAsync(OnboardingCase onboarding, CancellationToken cancellationToken)
    {
        var current = await facts.ReadAsync(onboarding.MemberUserId, cancellationToken);
        var changed = onboarding.ApplyEvaluation(OnboardingEvaluator.Evaluate(current, onboarding.OverriddenSteps), timeProvider.GetUtcNow());
        if (changed) await notifier.NotifyAsync(onboarding, cancellationToken);
        return current;
    }
}
