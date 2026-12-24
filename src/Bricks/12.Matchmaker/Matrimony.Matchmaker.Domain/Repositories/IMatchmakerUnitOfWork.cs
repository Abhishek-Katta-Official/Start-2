namespace Matrimony.Matchmaker.Domain.Repositories;

public interface IMatchmakerUnitOfWork
{
    Task<int?> TrySaveChangesAsync(CancellationToken cancellationToken);

    void Reset();
}
