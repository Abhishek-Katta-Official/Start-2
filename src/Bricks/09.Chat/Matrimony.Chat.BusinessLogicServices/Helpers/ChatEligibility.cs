using Matrimony.Chat.Domain.Rules;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Interests;
using Matrimony.SharedKernel.Safety;

namespace Matrimony.Chat.BusinessLogicServices.Helpers;

public sealed class ChatEligibility(IInterestConnectionReader connections, ChatMemberStatusGuard members, IPrivacyPolicyDecider privacy, IFeatureGate features)
{
    public const string RestrictedReason = "privacy_safety.restricted";

    public async Task EnsureCanChatAsync(Guid memberUserId, Guid otherMemberUserId, CancellationToken cancellationToken)
    {
        if (!await connections.AreConnectedAsync(memberUserId, otherMemberUserId, cancellationToken)) throw ChatErrors.NotAvailable();
        await members.EnsureBothActiveAsync(memberUserId, otherMemberUserId, cancellationToken);
        await EnsurePrivacyAllowsAsync(memberUserId, otherMemberUserId, cancellationToken);
        if (!await HasChatPlanAsync(memberUserId, otherMemberUserId, cancellationToken)) throw ChatErrors.UpgradeRequired();
    }

    public async Task<bool> IsAvailableAsync(Guid memberUserId, Guid otherMemberUserId, CancellationToken cancellationToken) =>
        await connections.AreConnectedAsync(memberUserId, otherMemberUserId, cancellationToken)
        && await members.AreBothActiveAsync(memberUserId, otherMemberUserId, cancellationToken)
        && await privacy.IsAllowedAsync(memberUserId, otherMemberUserId, PrivacyActions.SendMessage, cancellationToken)
        && await HasChatPlanAsync(memberUserId, otherMemberUserId, cancellationToken);

    private async Task EnsurePrivacyAllowsAsync(Guid memberUserId, Guid otherMemberUserId, CancellationToken cancellationToken)
    {
        var decision = await privacy.DecideOrDenyAsync(new PrivacyDecisionRequest(memberUserId, otherMemberUserId, PrivacyActions.SendMessage), cancellationToken);
        if (decision.ReasonCode == RestrictedReason) throw ChatErrors.Restricted();
        if (!decision.IsAllowed) throw ChatErrors.NotAvailable();
    }

    private async Task<bool> HasChatPlanAsync(Guid memberUserId, Guid otherMemberUserId, CancellationToken cancellationToken) =>
        await features.IsEnabledAsync(memberUserId, FeatureCodes.ChatEnabled, cancellationToken)
        || await features.IsEnabledAsync(otherMemberUserId, FeatureCodes.ChatEnabled, cancellationToken);
}
