namespace Matrimony.Preferences.Domain.Repositories;

public interface IPreferenceUnitOfWork
{
    Task<bool> SaveChangesAsync(CancellationToken cancellationToken);

    Task<string> NextPreferenceNumberAsync(CancellationToken cancellationToken);
}
