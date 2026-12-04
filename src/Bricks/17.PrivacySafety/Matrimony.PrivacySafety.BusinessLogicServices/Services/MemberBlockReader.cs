using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.SharedKernel.Safety;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Services;

public sealed class MemberBlockReader(IMemberBlockRepository repository) : IMemberBlockReader
{
    public Task<IReadOnlyList<Guid>> ListBlockedRelationsAsync(Guid userId, CancellationToken cancellationToken) =>
        repository.ListRelatedUserIdsAsync(userId, cancellationToken);
}
