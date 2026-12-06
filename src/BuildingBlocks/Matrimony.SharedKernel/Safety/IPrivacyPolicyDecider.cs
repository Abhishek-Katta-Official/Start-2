namespace Matrimony.SharedKernel.Safety;

public interface IPrivacyPolicyDecider
{
    Task<PrivacyDecision> DecideAsync(PrivacyDecisionRequest request, CancellationToken cancellationToken);

    Task<PrivacyWithheldSubjects> ListWithheldSubjectsAsync(Guid actorUserId, string action, CancellationToken cancellationToken);
}
