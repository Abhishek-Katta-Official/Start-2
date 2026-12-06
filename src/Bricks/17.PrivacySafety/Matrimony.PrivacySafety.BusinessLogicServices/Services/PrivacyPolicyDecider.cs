using Matrimony.PrivacySafety.BusinessLogicServices.Helpers;
using Matrimony.PrivacySafety.BusinessLogicServices.Mappers;
using Matrimony.PrivacySafety.Domain.Rules;
using Matrimony.SharedKernel.Safety;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Services;

public sealed class PrivacyPolicyDecider(PrivacyDecisionFactsReader factsReader, WithheldSubjectsReader withheldReader, TimeProvider timeProvider) : IPrivacyPolicyDecider
{
    public async Task<PrivacyDecision> DecideAsync(PrivacyDecisionRequest request, CancellationToken cancellationToken) =>
        PrivacyDecisionRules.Decide(await factsReader.ReadAsync(request, cancellationToken)).MapToDecision(timeProvider.GetUtcNow());

    public Task<PrivacyWithheldSubjects> ListWithheldSubjectsAsync(Guid actorUserId, string action, CancellationToken cancellationToken) =>
        withheldReader.ReadAsync(actorUserId, action, cancellationToken);
}
