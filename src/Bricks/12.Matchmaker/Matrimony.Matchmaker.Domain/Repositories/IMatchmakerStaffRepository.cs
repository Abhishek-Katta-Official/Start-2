using Matrimony.Matchmaker.Domain.Entities;

namespace Matrimony.Matchmaker.Domain.Repositories;

public interface IMatchmakerStaffRepository
{
    Task AddAsync(MatchmakerStaff entity, CancellationToken cancellationToken);

    Task<MatchmakerStaff?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<MatchmakerStaff>> ListAsync(CancellationToken cancellationToken);
}
