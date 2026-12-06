using Matrimony.Identity.BusinessLogicServices.Helpers;
using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.SharedKernel.Authorization;

namespace Matrimony.Identity.BusinessLogicServices.Services;

public sealed class SessionValidator(IUserSessionRepository sessions, IUserAccountRepository users, TenantSuspensionGuard tenantGuard, TimeProvider timeProvider) : ISessionValidator
{
    private static readonly TimeSpan ActivityResolution = TimeSpan.FromMinutes(5);

    public async Task<bool> IsActiveAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var session = await sessions.FindAsync(sessionId, cancellationToken);
        var isActive = session is not null && session.UserId == userId && session.IsActive(now) && await IsUserActiveAsync(userId, now, cancellationToken);
        if (isActive && now - session!.LastActivityOn > ActivityResolution) await TouchAsync(session, now, cancellationToken);
        return isActive;
    }

    private async Task<bool> IsUserActiveAsync(Guid userId, DateTimeOffset now, CancellationToken cancellationToken) =>
        await users.FindAsync(userId, cancellationToken) is { } user && user.CanStaySignedIn(now) && (user.Role == UserRole.Member || !await tenantGuard.IsBlockedAsync(userId, cancellationToken));

    private Task TouchAsync(Domain.Entities.UserSession session, DateTimeOffset now, CancellationToken cancellationToken)
    {
        session.Touch(now);
        return sessions.SaveChangesAsync(cancellationToken);
    }
}
