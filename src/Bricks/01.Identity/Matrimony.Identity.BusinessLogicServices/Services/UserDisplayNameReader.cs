using Matrimony.Identity.Domain.Repositories;
using Matrimony.SharedKernel.Directory;

namespace Matrimony.Identity.BusinessLogicServices.Services;

public sealed class UserDisplayNameReader(IUserAccountRepository users) : IUserDisplayNameReader
{
    private static readonly IReadOnlyDictionary<Guid, string> NoNames = new Dictionary<Guid, string>();

    public async Task<IReadOnlyDictionary<Guid, string>> ListDisplayNamesAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken) =>
        userIds.Count == 0 ? NoNames : await users.ListDisplayNamesAsync(userIds.Distinct().ToList(), cancellationToken);
}
