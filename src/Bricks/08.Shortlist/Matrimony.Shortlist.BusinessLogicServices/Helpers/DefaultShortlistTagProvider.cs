using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Repositories;
using Matrimony.Shortlist.Domain.Rules;

namespace Matrimony.Shortlist.BusinessLogicServices.Helpers;

public sealed class DefaultShortlistTagProvider(IShortlistTagRepository tags, IShortlistUnitOfWork unitOfWork)
{
    public async Task<IReadOnlyList<ShortlistTag>> EnsureAsync(Guid ownerUserId, CancellationToken cancellationToken)
    {
        var existing = await tags.ListForOwnerAsync(ownerUserId, cancellationToken);
        var missing = ShortlistTagRules.SystemTagNames.Where(name => !existing.Any(tag => string.Equals(tag.Name, name, StringComparison.OrdinalIgnoreCase))).ToList();
        missing.ForEach(name => tags.Add(ShortlistTag.CreateSystemDefined(ownerUserId, name)));
        if (missing.Count > 0) await unitOfWork.SaveChangesAsync(cancellationToken);
        return missing.Count > 0 ? await tags.ListForOwnerAsync(ownerUserId, cancellationToken) : existing;
    }
}
