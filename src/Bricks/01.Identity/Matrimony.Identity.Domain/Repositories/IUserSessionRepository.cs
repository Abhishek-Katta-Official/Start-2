using Matrimony.Identity.Domain.Entities;

namespace Matrimony.Identity.Domain.Repositories;

public interface IUserSessionRepository
{
    UserSession Add(UserSession session);

    RefreshToken Add(RefreshToken token);

    Task<UserSession?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<UserSession>> ListByUserAsync(Guid userId, CancellationToken cancellationToken);

    Task<RefreshToken?> FindTokenByHashAsync(string tokenHash, CancellationToken cancellationToken);

    Task<IReadOnlyList<RefreshToken>> ListActiveTokensAsync(Guid sessionId, CancellationToken cancellationToken);

    Task SaveSignInAsync(CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
