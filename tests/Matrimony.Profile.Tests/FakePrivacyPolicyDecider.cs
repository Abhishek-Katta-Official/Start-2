using Matrimony.SharedKernel.Safety;

namespace Matrimony.Profile.Tests;

public sealed class FakePrivacyPolicyDecider : IPrivacyPolicyDecider
{
    public IReadOnlyList<Guid> Withheld { get; init; } = [];

    public bool IsActorRestricted { get; init; }

    public bool IsUnavailable { get; init; }

    public int DecideCalls { get; private set; }

    public int WithheldCalls { get; private set; }

    public Task<PrivacyDecision> DecideAsync(PrivacyDecisionRequest request, CancellationToken cancellationToken)
    {
        DecideCalls++;
        return Task.FromResult(PrivacyDecision.FailClosed(DateTimeOffset.UtcNow));
    }

    public Task<PrivacyWithheldSubjects> ListWithheldSubjectsAsync(Guid actorUserId, string action, CancellationToken cancellationToken)
    {
        WithheldCalls++;
        return IsUnavailable ? throw new InvalidOperationException("Privacy service unavailable.") : Task.FromResult(new PrivacyWithheldSubjects(IsActorRestricted, Withheld));
    }
}
