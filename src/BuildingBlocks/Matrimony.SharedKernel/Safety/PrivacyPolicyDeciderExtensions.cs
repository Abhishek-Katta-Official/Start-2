namespace Matrimony.SharedKernel.Safety;

public static class PrivacyPolicyDeciderExtensions
{
    public static async Task<PrivacyDecision> DecideOrDenyAsync(this IPrivacyPolicyDecider decider, PrivacyDecisionRequest request, CancellationToken cancellationToken)
    {
        try
        {
            return await decider.DecideAsync(request, cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return PrivacyDecision.FailClosed(DateTimeOffset.UtcNow);
        }
    }

    public static async Task<bool> IsAllowedAsync(this IPrivacyPolicyDecider decider, Guid actorUserId, Guid subjectUserId, string action, CancellationToken cancellationToken) =>
        (await decider.DecideOrDenyAsync(new PrivacyDecisionRequest(actorUserId, subjectUserId, action), cancellationToken)).IsAllowed;
}
