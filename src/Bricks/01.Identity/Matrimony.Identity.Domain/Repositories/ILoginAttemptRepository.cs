using Matrimony.Identity.Domain.Entities;

namespace Matrimony.Identity.Domain.Repositories;

public interface ILoginAttemptRepository
{
    void Add(LoginAttempt attempt);

    Task<IReadOnlyList<LoginAttempt>> ListByUserAsync(Guid userId, int take, CancellationToken cancellationToken);

    Task<int> CountRecentFailuresAsync(string identifier, DateTimeOffset since, CancellationToken cancellationToken);
}
