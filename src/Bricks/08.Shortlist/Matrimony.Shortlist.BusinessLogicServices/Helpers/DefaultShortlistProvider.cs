using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Repositories;

namespace Matrimony.Shortlist.BusinessLogicServices.Helpers;

public sealed class DefaultShortlistProvider(IMemberShortlistRepository shortlists, TimeProvider timeProvider)
{
    public async Task<MemberShortlist> EnsureAsync(Guid ownerUserId, Guid actorUserId, CancellationToken cancellationToken) =>
        await shortlists.FindDefaultAsync(ownerUserId, cancellationToken)
        ?? shortlists.Add(MemberShortlist.CreateDefault(ownerUserId, actorUserId, timeProvider.GetUtcNow()));
}
