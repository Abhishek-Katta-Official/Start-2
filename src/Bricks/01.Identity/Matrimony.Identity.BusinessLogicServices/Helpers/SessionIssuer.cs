using Matrimony.Identity.BusinessLogicServices.Interfaces;
using Matrimony.Identity.BusinessLogicServices.Mappers;
using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.DTOs.Requests;
using Matrimony.Identity.DTOs.Responses;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public sealed class SessionIssuer(IUserSessionRepository sessions, SessionLimiter limiter, SessionStarter starter, IAccessTokenIssuer tokenIssuer, CredentialLookup credentials, TenantSuspensionGuard tenantGuard, TimeProvider timeProvider)
{
    public async Task<SessionResponse> IssueAsync(UserAccount user, ClientDevice device, bool isNewUser, CancellationToken cancellationToken)
    {
        await tenantGuard.EnsureNotBlockedAsync(user.Id, cancellationToken);
        var now = timeProvider.GetUtcNow();
        await limiter.EnforceAsync(user.Id, now, cancellationToken);
        var (session, refresh) = starter.Start(user, device, now);
        await sessions.SaveChangesAsync(cancellationToken);
        return user.MapToSession(tokenIssuer.Issue(user, session.Id), session.Id, refresh, isNewUser, await credentials.HasPasswordAsync(user.Id, cancellationToken));
    }
}
