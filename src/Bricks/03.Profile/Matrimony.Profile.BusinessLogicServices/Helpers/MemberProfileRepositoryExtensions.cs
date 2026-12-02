using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.Domain.Rules;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public static class MemberProfileRepositoryExtensions
{
    public static async Task EnsureAbsentAsync(this IMemberProfileRepository repository, Guid ownerUserId, CancellationToken cancellationToken)
    {
        if (await repository.FindByOwnerAsync(ownerUserId, cancellationToken) is not null) throw ProfileErrors.AlreadyExists();
    }
}
