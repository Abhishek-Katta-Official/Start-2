using Matrimony.Interest.Domain.Rules;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Matching;
using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel.Safety;

namespace Matrimony.Interest.BusinessLogicServices.Helpers;

public sealed class InterestEligibilityGuard(IMatchProfileSource profiles, IMemberStatusReader statuses, IMemberBlockReader blocks)
{
    private static readonly HashSet<string> UnavailableStatuses = ["Inactive", "Suspended", "ClosureRequested", "DeletionRequested", "Closed", "Merged"];

    public async Task EnsureCanSendAsync(Guid senderUserId, Guid receiverUserId, CancellationToken cancellationToken)
    {
        InterestRules.EnsureDifferentMembers(senderUserId, receiverUserId);
        if (!await IsActiveAsync(senderUserId, cancellationToken)) throw new BusinessRuleException("interest.sender_not_eligible", "Your membership and profile must be active and published before you send interests.");
        if (!await IsActiveAsync(receiverUserId, cancellationToken) || await IsBlockedAsync(senderUserId, receiverUserId, cancellationToken)) throw InterestErrors.NotAvailable();
    }

    public async Task<bool> IsBlockedAsync(Guid memberUserId, Guid otherMemberUserId, CancellationToken cancellationToken) =>
        (await blocks.ListBlockedRelationsAsync(memberUserId, cancellationToken)).Contains(otherMemberUserId);

    public async Task<bool> IsActiveAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        await profiles.FindPublishedAsync(memberUserId, cancellationToken) is not null
        && !IsUnavailable(await statuses.FindStatusAsync(memberUserId, cancellationToken));

    private static bool IsUnavailable(string? status) => status is not null && UnavailableStatuses.Contains(status);
}
