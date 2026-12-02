using Matrimony.MemberOnboarding.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.MemberOnboarding.Domain.Entities;

public sealed class OnboardingTransition : AuditableEntity
{
    private OnboardingTransition()
    {
    }

    public Guid CaseId { get; private set; }

    public OnboardingStatus FromStatus { get; private set; }

    public OnboardingStatus ToStatus { get; private set; }

    public string? Reason { get; private set; }

    public Guid? ActorUserId { get; private set; }

    public DateTimeOffset OccurredOn { get; private set; }

    public static OnboardingTransition Record(Guid caseId, OnboardingStatus from, OnboardingStatus to, string? reason, Guid? actorUserId, DateTimeOffset now) =>
        new() { CaseId = caseId, FromStatus = from, ToStatus = to, Reason = reason, ActorUserId = actorUserId, OccurredOn = now };
}
