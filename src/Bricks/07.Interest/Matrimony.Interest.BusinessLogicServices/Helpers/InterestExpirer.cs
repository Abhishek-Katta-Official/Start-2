using Matrimony.Interest.Domain.Repositories;

namespace Matrimony.Interest.BusinessLogicServices.Helpers;

public sealed class InterestExpirer(IInterestRequestRepository interests, TimeProvider timeProvider)
{
    public async Task<int> ExpireDueAsync(CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var expired = (await interests.ListDueForExpiryAsync(now, cancellationToken)).Count(interest => interest.ExpireIfDue(now));
        await interests.SaveChangesAsync(cancellationToken);
        return expired;
    }
}
