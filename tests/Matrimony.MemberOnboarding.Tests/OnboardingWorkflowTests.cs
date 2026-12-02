using Matrimony.MemberOnboarding.Domain.Enums;
using Matrimony.MemberOnboarding.Domain.Rules;
using Matrimony.SharedKernel;
using static Matrimony.MemberOnboarding.Tests.OnboardingTestData;

namespace Matrimony.MemberOnboarding.Tests;

public sealed class OnboardingWorkflowTests
{
    private static OnboardingStatus StatusOf(Domain.Values.OnboardingFacts facts) => OnboardingEvaluator.Evaluate(facts, new HashSet<string>()).Status;

    [Fact]
    public void NewCaseStartsInitiatedWithEveryConfiguredStep()
    {
        var onboarding = NewCase();
        Assert.Equal((OnboardingStatus.Initiated, OnboardingWorkflow.Steps.Count), (onboarding.Status, onboarding.Steps.Count));
    }

    [Theory]
    [InlineData(false, null, null, OnboardingStatus.AccountCreated)]
    [InlineData(true, null, null, OnboardingStatus.MemberCreated)]
    [InlineData(true, "Draft", null, OnboardingStatus.ProfileInProgress)]
    [InlineData(true, "Rejected", null, OnboardingStatus.ResubmissionRequired)]
    [InlineData(true, "Published", null, OnboardingStatus.Published)]
    [InlineData(true, "Archived", null, OnboardingStatus.Suspended)]
    [InlineData(true, "Draft", "Suspended", OnboardingStatus.Suspended)]
    public void StatusFollowsTheBricks(bool hasMember, string? profileStatus, string? memberStatus, OnboardingStatus expected) =>
        Assert.Equal(expected, StatusOf(Empty with { HasMember = hasMember, MemberStatus = memberStatus, ProfileId = profileStatus is null ? null : Guid.NewGuid(), ProfileStatus = profileStatus }));

    [Fact]
    public void SubmittedProfileWithoutApprovedPhotoIsUnderVerification() =>
        Assert.Equal(OnboardingStatus.UnderVerification, StatusOf(ReadyForReview with { ApprovedPhotoCount = 0 }));

    [Fact]
    public void SubmittedProfileWithApprovedPhotoIsUnderReview() =>
        Assert.Equal(OnboardingStatus.UnderReview, StatusOf(ReadyForReview));

    [Fact]
    public void EvaluationUpdatesProgressIssuesAndHistory()
    {
        var onboarding = NewCase();
        onboarding.ApplyEvaluation(OnboardingEvaluator.Evaluate(ReadyForReview, onboarding.OverriddenSteps), Now);
        Assert.Equal((OnboardingStatus.UnderReview, 82, 2), (onboarding.Status, onboarding.ProgressPercent, onboarding.Transitions.Count));
        Assert.Contains(onboarding.Issues, issue => issue.IsOpen && issue.StepCode == OnboardingWorkflow.Approval);
    }

    [Fact]
    public void MissingConsentBlocksApproval()
    {
        var evaluation = OnboardingEvaluator.Evaluate(ReadyForReview with { ActiveConsents = [] }, new HashSet<string>());
        Assert.Equal(["Consent and privacy"], OnboardingEvaluator.ListBlockingSteps(evaluation, new HashSet<string>()));
    }

    [Fact]
    public void OverriddenStepNoLongerBlocksApproval()
    {
        var onboarding = NewCase();
        onboarding.OverrideStep(OnboardingWorkflow.Consent, "Paper consent signed at the branch", Staff, Now);
        Assert.Empty(OnboardingEvaluator.ListBlockingSteps(OnboardingEvaluator.Evaluate(ReadyForReview with { ActiveConsents = [] }, onboarding.OverriddenSteps), onboarding.OverriddenSteps));
    }

    [Fact]
    public void OverrideNeedsAReason() =>
        Assert.Throws<BusinessRuleException>(() => NewCase().OverrideStep(OnboardingWorkflow.Photos, " ", Staff, Now));

    [Fact]
    public void ApprovalCannotBeOverridden() =>
        Assert.Equal("onboarding.not_overridable", Assert.Throws<BusinessRuleException>(() => NewCase().OverrideStep(OnboardingWorkflow.Approval, "because", Staff, Now)).Code);

    [Fact]
    public void CancelledCaseIgnoresLaterEvaluations()
    {
        var onboarding = NewCase();
        onboarding.Cancel("Duplicate registration", Staff, Now);
        Assert.False(onboarding.ApplyEvaluation(OnboardingEvaluator.Evaluate(ReadyForReview, onboarding.OverriddenSteps), Now));
    }

    [Fact]
    public void ResolvedProblemsCloseTheirIssues()
    {
        var onboarding = NewCase();
        onboarding.ApplyEvaluation(OnboardingEvaluator.Evaluate(Empty, onboarding.OverriddenSteps), Now);
        onboarding.ApplyEvaluation(OnboardingEvaluator.Evaluate(ReadyForReview, onboarding.OverriddenSteps), Now);
        Assert.DoesNotContain(onboarding.Issues, issue => issue.IsOpen && issue.StepCode == OnboardingWorkflow.Member);
    }
}
