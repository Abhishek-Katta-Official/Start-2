using Matrimony.SharedKernel.Safety;

namespace Matrimony.Search.Tests.Fakes;

public sealed class FakePrivacyPolicyDecider(params Guid[] withheld) : IPrivacyPolicyDecider
{
    public Task<PrivacyDecision> DecideAsync(PrivacyDecisionRequest request, CancellationToken cancellationToken) =>
        throw new NotSupportedException();

    public Task<PrivacyWithheldSubjects> ListWithheldSubjectsAsync(Guid actorUserId, string action, CancellationToken cancellationToken) =>
        Task.FromResult(new PrivacyWithheldSubjects(false, withheld));
}
