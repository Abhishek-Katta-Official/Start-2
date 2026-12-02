using Matrimony.MemberOnboarding.Domain.Rules;
using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Values;
using Matrimony.Profile.DTOs.Requests;

namespace Matrimony.MemberOnboarding.BusinessLogicServices.Helpers;

public sealed class OnboardingProfileActions(IProfileLifecycleService lifecycle, OnboardingCaseLoader loader, OnboardingRefresher refresher)
{
    public Task SubmitAsync(Guid memberUserId, Guid actorUserId, bool isStaff, CancellationToken cancellationToken) =>
        lifecycle.SubmitAsync(new ProfileCommand(memberUserId, new ProfileActor(actorUserId, actorUserId == memberUserId ? ProfileEditor.Member : isStaff ? ProfileEditor.Staff : ProfileEditor.Delegate)), cancellationToken);

    public async Task ApproveAsync(Guid memberUserId, Guid reviewerUserId, CancellationToken cancellationToken)
    {
        var onboarding = await loader.RequireAsync(memberUserId, cancellationToken);
        var facts = await refresher.RefreshAsync(onboarding, cancellationToken);
        var blocking = OnboardingEvaluator.ListBlockingSteps(OnboardingEvaluator.Evaluate(facts, onboarding.OverriddenSteps), onboarding.OverriddenSteps);
        if (blocking.Count > 0) throw OnboardingErrors.NotReady(blocking);
        await lifecycle.ApproveAsync(facts.ProfileId ?? throw OnboardingErrors.NoProfile(), reviewerUserId, cancellationToken);
    }

    public async Task RejectAsync(Guid memberUserId, Guid reviewerUserId, string? reason, CancellationToken cancellationToken)
    {
        var onboarding = await loader.RequireAsync(memberUserId, cancellationToken);
        var facts = await refresher.RefreshAsync(onboarding, cancellationToken);
        await lifecycle.RejectAsync(facts.ProfileId ?? throw OnboardingErrors.NoProfile(), reviewerUserId, new RejectProfileRequest(reason ?? string.Empty), cancellationToken);
    }
}
