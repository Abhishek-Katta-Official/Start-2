using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Enums;

namespace Matrimony.PrivacySafety.Domain.Repositories;

public interface ISafetyRestrictionRepository
{
    void Add(SafetyRestriction restriction);

    Task<SafetyRestriction?> FindAsync(Guid restrictionId, CancellationToken cancellationToken);

    Task<IReadOnlyList<SafetyRestriction>> ListBySubjectAsync(Guid subjectUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<SafetyRestriction>> ListPendingApprovalAsync(int take, CancellationToken cancellationToken);

    Task<IReadOnlyList<SafetyRestriction>> ListDueToExpireAsync(DateTimeOffset now, int take, CancellationToken cancellationToken);

    Task<IReadOnlySet<RestrictionType>> ListTypesInForceAsync(Guid subjectUserId, DateTimeOffset now, CancellationToken cancellationToken);

    Task<IReadOnlyList<Guid>> ListSubjectIdsInForceAsync(IReadOnlyCollection<RestrictionType> types, DateTimeOffset now, CancellationToken cancellationToken);

    Task<int> CountInForceAsync(DateTimeOffset now, CancellationToken cancellationToken);
}
