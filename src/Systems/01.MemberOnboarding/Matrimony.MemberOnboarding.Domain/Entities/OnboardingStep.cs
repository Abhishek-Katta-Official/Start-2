using Matrimony.MemberOnboarding.Domain.Enums;
using Matrimony.MemberOnboarding.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.MemberOnboarding.Domain.Entities;

public sealed class OnboardingStep : AuditableEntity
{
    private OnboardingStep()
    {
    }

    public Guid CaseId { get; private set; }

    public string Code { get; private set; } = string.Empty;

    public int Sequence { get; private set; }

    public bool IsRequired { get; private set; }

    public OnboardingStepStatus Status { get; private set; }

    public DateTimeOffset? CompletedOn { get; private set; }

    public Guid? OverriddenByUserId { get; private set; }

    public string? OverrideReason { get; private set; }

    public bool IsDone => Status != OnboardingStepStatus.Pending;

    public static OnboardingStep Create(Guid caseId, OnboardingStepDefinition definition) =>
        new() { CaseId = caseId, Code = definition.Code, Sequence = definition.Sequence, IsRequired = definition.IsRequired, Status = OnboardingStepStatus.Pending };

    public void Record(bool isComplete, DateTimeOffset now) =>
        (Status, CompletedOn) = isComplete
            ? (OnboardingStepStatus.Completed, CompletedOn ?? now)
            : Status == OnboardingStepStatus.Overridden ? (Status, CompletedOn) : (OnboardingStepStatus.Pending, null);

    public void Override(Guid actorUserId, string reason, DateTimeOffset now) =>
        (Status, CompletedOn, OverriddenByUserId, OverrideReason) = (OnboardingStepStatus.Overridden, now, actorUserId, reason);
}
