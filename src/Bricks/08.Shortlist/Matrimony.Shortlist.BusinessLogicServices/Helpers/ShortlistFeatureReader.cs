using Matrimony.Shortlist.Domain.Repositories;
using Matrimony.Shortlist.Domain.Values;

namespace Matrimony.Shortlist.BusinessLogicServices.Helpers;

public sealed class ShortlistFeatureReader(IShortlistSettingsRepository settings)
{
    public async Task<ShortlistFeatureLimits> ReadAsync(CancellationToken cancellationToken) =>
        (await settings.ReadCurrentAsync(cancellationToken)).ReadFeatureLimits();
}
