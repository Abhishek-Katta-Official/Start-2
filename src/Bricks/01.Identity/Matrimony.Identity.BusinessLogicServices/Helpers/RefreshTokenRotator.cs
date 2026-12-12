using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.Domain.Rules;
using Matrimony.Identity.Models.ValueObjects;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public sealed class RefreshTokenRotator(IUserSessionRepository sessions, IUserAccountRepository users, SessionStarter starter, SessionLimiter limiter, IIdentityUnitOfWork unitOfWork, TenantSuspensionGuard tenantGuard, TimeProvider timeProvider)
{
    public async Task<(UserAccount User, UserSession Session, IssuedRefreshToken Issued)> RotateAsync(string? rawToken, string? ipAddress, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var token = await RequireTokenAsync(rawToken, now, cancellationToken);
        var (session, user) = await ResumeSessionAsync(token, now, cancellationToken);
        var (issued, stored) = starter.IssueRefreshToken(session, now, ipAddress);
        token.RotateTo(stored, now, ipAddress);
        return (user, session, issued);
    }

    private async Task<RefreshToken> RequireTokenAsync(string? rawToken, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var token = string.IsNullOrWhiteSpace(rawToken) ? null : await sessions.FindTokenByHashAsync(RefreshTokenHashing.Hash(rawToken), cancellationToken);
        if (token is null) throw IdentityErrors.SessionExpired();
        if (!token.IsUsable(now)) await RejectAsync(token, now, cancellationToken);
        return token;
    }

    private async Task RejectAsync(RefreshToken token, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var session = token.IsReused ? await sessions.FindAsync(token.SessionId, cancellationToken) : null;
        if (session is not null) await limiter.RevokeAsync(session, now, "Refresh token reused", cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        throw IdentityErrors.SessionExpired();
    }

    private async Task<(UserSession Session, UserAccount User)> ResumeSessionAsync(RefreshToken token, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var (session, user) = await RequireSessionAsync(token, now, cancellationToken);
        user.RecordActivity(now);
        return (session, user);
    }

    private async Task<(UserSession Session, UserAccount User)> RequireSessionAsync(RefreshToken token, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var session = await sessions.FindAsync(token.SessionId, cancellationToken);
        var user = await users.FindAsync(token.UserId, cancellationToken);
        var isValid = session is not null && session.IsActive(now) && user is not null && user.CanStaySignedIn(now) && !await tenantGuard.IsBlockedAsync(user.Id, cancellationToken);
        return isValid ? (session!, user!) : throw IdentityErrors.SessionExpired();
    }
}
