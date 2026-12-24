using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.Infrastructure.Helpers;
using Matrimony.Identity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Identity.Infrastructure.Repositories;

public sealed class UserSessionRepository(IdentityDbContext context) : IUserSessionRepository
{
    public UserSession Add(UserSession session) => context.UserSessions.Add(session).Entity;

    public RefreshToken Add(RefreshToken token) => context.RefreshTokens.Add(token).Entity;

    public Task<UserSession?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.UserSessions.FirstOrDefaultAsync(session => session.Id == id, cancellationToken);

    public async Task<IReadOnlyList<UserSession>> ListByUserAsync(Guid userId, CancellationToken cancellationToken) =>
        await context.UserSessions.Where(session => session.UserId == userId).OrderByDescending(session => session.LastActivityOn).Take(50).ToListAsync(cancellationToken);

    public Task<RefreshToken?> FindTokenByHashAsync(string tokenHash, CancellationToken cancellationToken) =>
        context.RefreshTokens.FirstOrDefaultAsync(token => token.TokenHash == tokenHash, cancellationToken);

    public async Task<IReadOnlyList<RefreshToken>> ListActiveTokensAsync(Guid sessionId, CancellationToken cancellationToken) =>
        await context.RefreshTokens.Where(token => token.SessionId == sessionId && token.RevokedOn == null).ToListAsync(cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);

    public async Task SaveSignInAsync(CancellationToken cancellationToken)
    {
        for (var attempt = 1; !await TrySaveSignInAsync(attempt, cancellationToken); attempt++)
        {
        }
    }

    private async Task<bool> TrySaveSignInAsync(int attempt, CancellationToken cancellationToken)
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateConcurrencyException conflict)
        {
            await SignInConflictResolver.ResolveAsync(conflict, attempt, cancellationToken);
            return false;
        }
    }
}
