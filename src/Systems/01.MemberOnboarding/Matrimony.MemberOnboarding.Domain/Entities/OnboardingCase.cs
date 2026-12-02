using Matrimony.MemberOnboarding.Domain.Enums;
using Matrimony.MemberOnboarding.Domain.Rules;
using Matrimony.MemberOnboarding.Domain.Values;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.MemberOnboarding.Domain.Entities;

public sealed class OnboardingCase : AuditableEntity
{
    private readonly List<OnboardingStep> steps = [];
    private readonly List<OnboardingIssue> issues = [];
    private readonly List<OnboardingTransition> transitions = [];

    private OnboardingCase()
    {
    }

    public Guid MemberUserId { get; private set; }

    public OnboardingChannel Channel { get; private set; }

    public OnboardingStatus Status { get; private set; }

    public string WorkflowVersion { get; private set; } = OnboardingWorkflow.Version;

    public Guid StartedByUserId { get; private set; }

    public DateTimeOffset StartedOn { get; private set; }

    public Guid? AssignedToUserId { get; private set; }

    public Guid? TenantId { get; private set; }

    public Guid? BranchId { get; private set; }

    public int ProgressPercent { get; private set; }

    public DateTimeOffset? LastEvaluatedOn { get; private set; }

    public DateTimeOffset? PublishedOn { get; private set; }

    public DateTimeOffset? CancelledOn { get; private set; }

    public IReadOnlyList<OnboardingStep> Steps => steps;

    public IReadOnlyList<OnboardingIssue> Issues => issues;

    public IReadOnlyList<OnboardingTransition> Transitions => transitions;

    public bool IsCancelled => Status == OnboardingStatus.Cancelled;

    public IReadOnlySet<string> OverriddenSteps => steps.Where(step => step.Status == OnboardingStepStatus.Overridden).Select(step => step.Code).ToHashSet();

    public static OnboardingCase Start(Guid memberUserId, OnboardingChannel channel, Guid actorUserId, DateTimeOffset now)
    {
        var onboarding = new OnboardingCase { MemberUserId = memberUserId, Channel = channel, Status = OnboardingStatus.Initiated, StartedByUserId = actorUserId, StartedOn = now };
        onboarding.steps.AddRange(OnboardingWorkflow.Steps.Select(definition => OnboardingStep.Create(onboarding.Id, definition)));
        onboarding.transitions.Add(OnboardingTransition.Record(onboarding.Id, OnboardingStatus.Initiated, OnboardingStatus.Initiated, $"Started through {channel}", actorUserId, now));
        return onboarding;
    }

    public bool ApplyEvaluation(OnboardingEvaluation evaluation, DateTimeOffset now)
    {
        var before = DescribeState();
        var statusChanged = !IsCancelled && ApplyResults(evaluation, now);
        if (DescribeState() != before) LastEvaluatedOn = now;
        return statusChanged;
    }

    public void Assign(Guid assigneeUserId, Guid actorUserId, DateTimeOffset now)
    {
        AssignedToUserId = assigneeUserId;
        transitions.Add(OnboardingTransition.Record(Id, Status, Status, $"Assigned to {assigneeUserId}", actorUserId, now));
    }

    public void OverrideStep(string code, string? reason, Guid actorUserId, DateTimeOffset now)
    {
        if (!OnboardingWorkflow.Require(code).CanBeOverridden) throw OnboardingErrors.NotOverridable(code);
        var text = reason.TrimToNull() ?? throw OnboardingErrors.ReasonRequired();
        steps.Single(step => step.Code == code).Override(actorUserId, text, now);
        transitions.Add(OnboardingTransition.Record(Id, Status, Status, $"Step {code} overridden: {text}", actorUserId, now));
    }

    public void Cancel(string? reason, Guid actorUserId, DateTimeOffset now)
    {
        var text = reason.TrimToNull() ?? throw OnboardingErrors.ReasonRequired();
        CancelledOn = now;
        ChangeStatus(OnboardingStatus.Cancelled, text, actorUserId, now);
    }

    public void EnsureOpen()
    {
        if (IsCancelled) throw OnboardingErrors.Closed();
    }

    private bool ChangeStatus(OnboardingStatus status, string? reason, Guid? actorUserId, DateTimeOffset now)
    {
        if (status == Status) return false;
        transitions.Add(OnboardingTransition.Record(Id, Status, status, reason, actorUserId, now));
        (Status, PublishedOn) = (status, status == OnboardingStatus.Published ? PublishedOn ?? now : PublishedOn);
        return true;
    }

    private bool ApplyResults(OnboardingEvaluation evaluation, DateTimeOffset now)
    {
        evaluation.Steps.ToList().ForEach(result => steps.Single(step => step.Code == result.Code).Record(result.IsComplete, now));
        SyncIssues(evaluation, now);
        (TenantId, BranchId, ProgressPercent) = (evaluation.TenantId, evaluation.BranchId, OnboardingProgress.Calculate(steps));
        return ChangeStatus(evaluation.Status, null, null, now);
    }

    private string DescribeState() =>
        $"{Status}|{ProgressPercent}|{TenantId}|{BranchId}|{string.Join(",", steps.Select(step => step.Status))}|{issues.Count(issue => issue.IsOpen)}|{issues.Count}";

    private void SyncIssues(OnboardingEvaluation evaluation, DateTimeOffset now)
    {
        var current = evaluation.Steps.Where(step => step.Issue is not null && !OverriddenSteps.Contains(step.Code)).ToList();
        issues.Where(issue => issue.IsOpen && !current.Any(step => step.Code == issue.StepCode && step.Issue == issue.Message)).ToList().ForEach(issue => issue.Resolve(now));
        issues.AddRange(current.Where(step => !issues.Any(issue => issue.IsOpen && issue.StepCode == step.Code && issue.Message == step.Issue)).Select(step => OnboardingIssue.Raise(Id, step.Code, step.Issue!, now)));
    }
}
