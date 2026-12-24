using Matrimony.Verification.Domain.Entities;
using Matrimony.Verification.Domain.Enums;
using Matrimony.Verification.Domain.Values;

namespace Matrimony.Verification.Domain.Repositories;

public interface IVerificationCaseRepository
{
    void Add(VerificationCase item);

    Task<VerificationCase?> FindAsync(Guid caseId, CancellationToken cancellationToken);

    Task<IReadOnlyList<VerificationCase>> ListByMemberAsync(Guid memberUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<VerificationCase>> ListVerifiedAsync(IReadOnlyCollection<Guid> memberUserIds, DateTimeOffset now, CancellationToken cancellationToken);

    Task<IReadOnlyList<VerificationCase>> ListInScopeAsync(VerificationScopeFilter scope, IReadOnlyCollection<VerificationCaseStatus> statuses, int take, CancellationToken cancellationToken);

    Task<IReadOnlyList<VerificationCase>> ListDueToExpireAsync(DateTimeOffset now, int take, CancellationToken cancellationToken);

    Task<IReadOnlyList<VerificationCase>> ListDueForReminderAsync(DateTimeOffset now, int take, CancellationToken cancellationToken);

    Task<IReadOnlyList<VerificationCase>> ListDueForPurgeAsync(DateTimeOffset now, int take, CancellationToken cancellationToken);
}
