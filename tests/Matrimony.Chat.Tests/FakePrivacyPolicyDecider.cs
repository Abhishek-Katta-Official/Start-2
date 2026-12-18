using Matrimony.SharedKernel.Safety;

namespace Matrimony.Chat.Tests;

public sealed class FakePrivacyPolicyDecider : IPrivacyPolicyDecider
{
    public int DecisionCount { get; private set; }

    public Task<PrivacyDecision> DecideAsync(PrivacyDecisionRequest request, CancellationToken cancellationToken)
    {
        DecisionCount++;
        return Task.FromResult(new PrivacyDecision(PrivacyDecisionOutcome.Allow, "privacy_safety.allowed", "test", [], ChatTestData.Now));
    }

    public Task<PrivacyWithheldSubjects> ListWithheldSubjectsAsync(Guid actorUserId, string action, CancellationToken cancellationToken) =>
        throw new NotSupportedException();
}
