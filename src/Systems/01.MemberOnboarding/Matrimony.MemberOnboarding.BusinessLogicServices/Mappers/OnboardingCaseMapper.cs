using Matrimony.MemberOnboarding.Domain.Entities;
using Matrimony.MemberOnboarding.Domain.Rules;
using Matrimony.MemberOnboarding.DTOs.Responses;

namespace Matrimony.MemberOnboarding.BusinessLogicServices.Mappers;

public static class OnboardingCaseMapper
{
    public static OnboardingCaseResponse MapToResponse(this OnboardingCase onboarding) =>
        new(
            onboarding.Id,
            onboarding.MemberUserId,
            onboarding.Channel.ToString(),
            onboarding.Status.ToString(),
            onboarding.WorkflowVersion,
            onboarding.ProgressPercent,
            onboarding.Steps.Count(step => step.IsRequired && step.IsDone),
            onboarding.Steps.Count(step => step.IsRequired),
            onboarding.AssignedToUserId,
            onboarding.TenantId,
            onboarding.BranchId,
            onboarding.StartedOn,
            onboarding.LastEvaluatedOn,
            onboarding.PublishedOn,
            onboarding.Steps.OrderBy(step => step.Sequence).Select(MapStep).ToList(),
            onboarding.Issues.Where(issue => issue.IsOpen).Select(issue => new OnboardingIssueResponse(issue.StepCode, issue.Message, issue.RaisedOn)).ToList(),
            onboarding.Transitions.OrderByDescending(transition => transition.OccurredOn).Select(transition => new OnboardingTransitionResponse(transition.FromStatus.ToString(), transition.ToStatus.ToString(), transition.Reason, transition.ActorUserId, transition.OccurredOn)).ToList());

    public static OnboardingCaseSummaryResponse MapToSummary(this OnboardingCase onboarding) =>
        new(onboarding.MemberUserId, onboarding.Channel.ToString(), onboarding.Status.ToString(), onboarding.ProgressPercent,
            onboarding.Steps.OrderBy(step => step.Sequence).FirstOrDefault(step => step.IsRequired && !step.IsDone) is { } next ? OnboardingWorkflow.Require(next.Code).Label : null,
            onboarding.AssignedToUserId, onboarding.BranchId, onboarding.StartedOn, onboarding.LastEvaluatedOn);

    private static OnboardingStepResponse MapStep(OnboardingStep step)
    {
        var definition = OnboardingWorkflow.Require(step.Code);
        return new OnboardingStepResponse(step.Code, definition.Label, definition.Guidance, step.Sequence, step.IsRequired, definition.CanBeOverridden, step.Status.ToString(), step.CompletedOn, step.OverrideReason);
    }
}
