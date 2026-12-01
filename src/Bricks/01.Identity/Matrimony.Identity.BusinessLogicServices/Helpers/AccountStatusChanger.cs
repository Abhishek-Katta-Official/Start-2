using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Enums;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public sealed class AccountStatusChanger(SessionLimiter limiter, TimeProvider timeProvider)
{
    private static readonly AccountAction[] Restricting = [AccountAction.Suspend, AccountAction.Deactivate, AccountAction.Lock, AccountAction.RequestDeletion];

    public async Task ChangeAsync(UserAccount user, AccountAction action, string? reason, CancellationToken cancellationToken)
    {
        var isRestricting = Restricting.Contains(action);
        user.Apply(action, isRestricting ? RequireReason(reason) : reason);
        if (isRestricting) await limiter.RevokeAllAsync(user.Id, null, timeProvider.GetUtcNow(), cancellationToken);
    }

    private static string RequireReason(string? reason) =>
        reason.TrimToNull() ?? throw new BusinessRuleException("identity.reason_required", "Give a reason for this account change.");
}
