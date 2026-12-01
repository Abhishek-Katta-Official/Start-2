using Matrimony.Identity.BusinessLogicServices.Helpers;
using Matrimony.Identity.BusinessLogicServices.Interfaces;
using Matrimony.Identity.BusinessLogicServices.Mappers;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.Domain.Rules;
using Matrimony.Identity.DTOs.Requests;
using Matrimony.Identity.DTOs.Responses;

namespace Matrimony.Identity.BusinessLogicServices.Services;

public sealed class SessionService(
    RefreshTokenRotator rotator,
    IAccessTokenIssuer tokenIssuer,
    CredentialLookup credentials,
    IUserSessionRepository sessions,
    SessionLimiter limiter,
    IIdentityUnitOfWork unitOfWork,
    TimeProvider timeProvider) : ISessionService
{
    public async Task<SessionResponse> RefreshAsync(string? refreshToken, ClientDevice device, CancellationToken cancellationToken)
    {
        var (user, session, issued) = await rotator.RotateAsync(refreshToken, device.IpAddress, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return user.MapToSession(tokenIssuer.Issue(user, session.Id), session.Id, issued, false, await credentials.HasPasswordAsync(user.Id, cancellationToken));
    }

    public async Task<AcceptedResponse> SignOutAsync(Guid userId, Guid? sessionId, CancellationToken cancellationToken)
    {
        await RevokeOwnAsync(userId, sessionId ?? Guid.Empty, cancellationToken);
        return new AcceptedResponse("Signed out.", null);
    }

    public async Task<AcceptedResponse> SignOutEverywhereAsync(Guid userId, CancellationToken cancellationToken)
    {
        await limiter.RevokeAllAsync(userId, null, timeProvider.GetUtcNow(), cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return new AcceptedResponse("Signed out on every device.", null);
    }

    public async Task<IReadOnlyList<SessionInfoResponse>> ListAsync(Guid userId, Guid? currentSessionId, CancellationToken cancellationToken) =>
        (await sessions.ListByUserAsync(userId, cancellationToken)).MapToInfos(currentSessionId, timeProvider.GetUtcNow());

    public async Task<IReadOnlyList<SessionInfoResponse>> RevokeAsync(Guid userId, Guid sessionId, Guid? currentSessionId, CancellationToken cancellationToken)
    {
        await RevokeOwnAsync(userId, sessionId, cancellationToken);
        return await ListAsync(userId, currentSessionId, cancellationToken);
    }

    private async Task RevokeOwnAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken)
    {
        var session = await sessions.FindAsync(sessionId, cancellationToken);
        if (session is null || session.UserId != userId) throw IdentityErrors.NotFound("session");
        await limiter.RevokeAsync(session, timeProvider.GetUtcNow(), "Signed out", cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
