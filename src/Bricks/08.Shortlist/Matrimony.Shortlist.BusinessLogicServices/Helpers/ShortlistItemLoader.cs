using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Repositories;

namespace Matrimony.Shortlist.BusinessLogicServices.Helpers;

public sealed class ShortlistItemLoader(IMemberShortlistRepository shortlists, IShortlistEntryRepository entries)
{
    public Task<ShortlistEntry> RequireAsync(Guid ownerUserId, Guid itemId, CancellationToken cancellationToken) =>
        entries.RequireOwnedAsync(ownerUserId, itemId, cancellationToken);

    public async Task<ShortlistEntry> RequireEditableAsync(Guid ownerUserId, Guid itemId, CancellationToken cancellationToken)
    {
        var entry = await entries.RequireOwnedAsync(ownerUserId, itemId, cancellationToken);
        (await shortlists.RequireOwnedAsync(ownerUserId, entry.ShortlistId, cancellationToken)).EnsureActive();
        return entry;
    }
}
