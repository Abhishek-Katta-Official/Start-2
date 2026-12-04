using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Enums;

namespace Matrimony.Interest.Domain.Repositories;

public interface IInterestPolicyRepository
{
    InterestPolicy Add(InterestPolicy entity);

    Task<InterestPolicy?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<InterestPolicy?> FindPublishedAsync(InterestPolicyScope scope, Guid? scopeId, CancellationToken cancellationToken);

    Task<IReadOnlyList<InterestPolicy>> ListAsync(InterestPolicyScope? scope, Guid? scopeId, CancellationToken cancellationToken);

    Task<int> NextVersionAsync(InterestPolicyScope scope, Guid? scopeId, CancellationToken cancellationToken);
}
