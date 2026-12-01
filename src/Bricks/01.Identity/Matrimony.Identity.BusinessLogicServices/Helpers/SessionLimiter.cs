using Matrimony.Identity.BusinessLogicServices.Options;
using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Repositories;
using Microsoft.Extensions.Options;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public sealed class SessionLimiter(IUserSessionRepository sessions, IOptions<IdentityPolicyOptions> options)
{
    public async Task EnforceAsync(Guid userId, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var active = (await sessions.ListByUserAsync(userId, cancellationToken)).Where(session => session.IsActive(now)).OrderBy(session => session.LastActivityOn).ToList();
        foreach (var session in active.Take(Math.Max(0, active.Count - options.Value.MaximumConcurrentSessions + 1)))
        {
            await RevokeAsync(session, now, "Session limit reached", cancellationToken);
        }
    }

    public async Task RevokeAllAsync(Guid userId, Guid? keepSessionId, DateTimeOffset now, CancellationToken cancellationToken)
    {
        foreach (var session in (await sessions.ListByUserAsync(userId, cancellationToken)).Where(session => session.Id != keepSessionId && session.IsActive(now)))
        {
            await RevokeAsync(session, now, "Signed out everywhere", cancellationToken);
        }
    }

    public async Task RevokeAsync(UserSession session, DateTimeOffset now, string reason, CancellationToken cancellationToken)
    {
        session.Revoke(now, reason);
        foreach (var token in await sessions.ListActiveTokensAsync(session.Id, cancellationToken))
        {
            token.Revoke(now, null);
        }
    }
}
