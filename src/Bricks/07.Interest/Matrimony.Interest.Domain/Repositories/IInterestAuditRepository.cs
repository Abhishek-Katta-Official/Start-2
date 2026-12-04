using Matrimony.Interest.Domain.Entities;

namespace Matrimony.Interest.Domain.Repositories;

public interface IInterestAuditRepository
{
    InterestAudit Add(InterestAudit entity);

    Task<IReadOnlyList<InterestAudit>> ListAsync(Guid? interestRequestId, int take, CancellationToken cancellationToken);
}
