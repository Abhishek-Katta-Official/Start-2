using Matrimony.Admin.Domain.Entities;

namespace Matrimony.Admin.Domain.Repositories;

public interface IBackOfficeCaseRepository
{
    BackOfficeCase Add(BackOfficeCase backOfficeCase);

    Task<BackOfficeCase?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<BackOfficeCase>> ListAsync(CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
