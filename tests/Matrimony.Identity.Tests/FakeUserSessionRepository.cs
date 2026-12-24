using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Repositories;

namespace Matrimony.Identity.Tests;

public sealed class FakeUserSessionRepository : IUserSessionRepository
{
    public UserSession Add(UserSession session) => throw new NotSupportedException();

    public RefreshToken Add(RefreshToken token) => throw new NotSupportedException();

    public Task<UserSession?> FindAsync(Guid id, CancellationToken cancellationToken) => throw new NotSupportedException();

    public Task<IReadOnlyList<UserSession>> ListByUserAsync(Guid userId, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<UserSession>>([]);

    public Task<RefreshToken?> FindTokenByHashAsync(string tokenHash, CancellationToken cancellationToken) => throw new NotSupportedException();

    public Task<IReadOnlyList<RefreshToken>> ListActiveTokensAsync(Guid sessionId, CancellationToken cancellationToken) => throw new NotSupportedException();

    public Task SaveChangesAsync(CancellationToken cancellationToken) => throw new NotSupportedException();

    public Task SaveSignInAsync(CancellationToken cancellationToken) => throw new NotSupportedException();
}
