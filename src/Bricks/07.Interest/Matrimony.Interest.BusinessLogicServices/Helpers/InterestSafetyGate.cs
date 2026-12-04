using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Rules;
using Matrimony.Interest.Domain.Values;

namespace Matrimony.Interest.BusinessLogicServices.Helpers;

public sealed class InterestSafetyGate(InterestEligibilityGuard eligibility, InterestSafetyEnforcer enforcer, InterestCommitter committer)
{
    public async Task EnsurePairAllowedAsync(InterestRequest interest, InterestChange change, CancellationToken cancellationToken)
    {
        if (!await eligibility.IsBlockedAsync(interest.SenderUserId, interest.ReceiverUserId, cancellationToken)) return;
        enforcer.BlockRequest(interest, change.Because(InterestSafetyEnforcer.BlockReason));
        await committer.CommitAsync(cancellationToken);
        throw InterestErrors.NotAvailable();
    }

    public async Task EnsureCounterpartActiveAsync(InterestRequest interest, Guid memberUserId, CancellationToken cancellationToken)
    {
        if (!await eligibility.IsActiveAsync(interest.OtherMember(memberUserId), cancellationToken)) throw InterestErrors.NotAvailable();
    }
}
