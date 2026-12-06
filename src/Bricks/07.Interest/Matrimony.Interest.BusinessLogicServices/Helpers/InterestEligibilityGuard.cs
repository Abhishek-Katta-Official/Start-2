using Matrimony.Interest.Domain.Rules;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Matching;
using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel.Safety;

namespace Matrimony.Interest.BusinessLogicServices.Helpers;

public sealed class InterestEligibilityGuard(IMatchProfileSource profiles, IMemberStatusReader statuses, IMemberBlockReader blocks, IPrivacyPolicyDecider privacy)
{
    public const string RestrictedReason = "privacy_safety.restricted";

    private static readonly HashSet<string> UnavailableStatuses = ["Inactive", "Suspended", "ClosureRequested", "DeletionRequested", "Closed", "Merged"];

    public async Task EnsureCanSendAsync(Guid senderUserId, Guid receiverUserId, CancellationToken cancellationToken)
    {
        InterestRules.EnsureDifferentMembers(senderUserId, receiverUserId);
        if (!await IsActiveAsync(senderUserId, cancellationToken)) throw new BusinessRuleException("interest.sender_not_eligible", "Your membership and profile must be active and published before you send interests.");
        if (!await IsActiveAsync(receiverUserId, cancellationToken)) throw InterestErrors.NotAvailable();
        await EnsurePrivacyAllowsAsync(senderUserId, receiverUserId, cancellationToken);
    }

    public async Task<bool> IsBlockedAsync(Guid memberUserId, Guid otherMemberUserId, CancellationToken cancellationToken) =>
        (await blocks.ListBlockedRelationsAsync(memberUserId, cancellationToken)).Contains(otherMemberUserId);

    public async Task<bool> IsActiveAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        await profiles.FindPublishedAsync(memberUserId, cancellationToken) is not null
        && !IsUnavailable(await statuses.FindStatusAsync(memberUserId, cancellationToken));

    private async Task EnsurePrivacyAllowsAsync(Guid senderUserId, Guid receiverUserId, CancellationToken cancellationToken)
    {
        var decision = await privacy.DecideOrDenyAsync(new PrivacyDecisionRequest(senderUserId, receiverUserId, PrivacyActions.SendInterest), cancellationToken);
        if (decision.ReasonCode == RestrictedReason) throw new BusinessRuleException(RestrictedReason, "Sending interests is not available for your account right now.");
        if (!decision.IsAllowed) throw InterestErrors.NotAvailable();
    }

    private static bool IsUnavailable(string? status) => status is not null && UnavailableStatuses.Contains(status);
}
