namespace Matrimony.Chat.Domain.Repositories;

public interface IChatUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
