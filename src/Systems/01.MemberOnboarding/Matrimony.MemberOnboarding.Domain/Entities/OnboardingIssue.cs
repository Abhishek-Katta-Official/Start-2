using Matrimony.SharedKernel;

namespace Matrimony.MemberOnboarding.Domain.Entities;

public sealed class OnboardingIssue : AuditableEntity
{
    private OnboardingIssue()
    {
    }

    public Guid CaseId { get; private set; }

    public string StepCode { get; private set; } = string.Empty;

    public string Message { get; private set; } = string.Empty;

    public DateTimeOffset RaisedOn { get; private set; }

    public DateTimeOffset? ResolvedOn { get; private set; }

    public bool IsOpen => ResolvedOn is null;

    public static OnboardingIssue Raise(Guid caseId, string stepCode, string message, DateTimeOffset now) =>
        new() { CaseId = caseId, StepCode = stepCode, Message = message.Length > 500 ? message[..500] : message, RaisedOn = now };

    public void Resolve(DateTimeOffset now) => ResolvedOn = now;
}
