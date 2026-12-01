using Matrimony.Identity.BusinessLogicServices.Helpers;
using Matrimony.Identity.BusinessLogicServices.Interfaces;
using Matrimony.Identity.BusinessLogicServices.Mappers;
using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.Domain.Rules;
using Matrimony.Identity.DTOs.Requests;
using Matrimony.Identity.DTOs.Responses;

namespace Matrimony.Identity.BusinessLogicServices.Services;

public sealed class UserAdministrationService(
    IUserAccountRepository users,
    UserLookup lookup,
    UserDetailsReader detailsReader,
    AccountStatusChanger statusChanger,
    IUserSessionRepository sessions,
    SessionLimiter limiter,
    IIdentityUnitOfWork unitOfWork,
    TimeProvider timeProvider) : IUserAdministrationService
{
    public async Task<UserPageResponse> SearchAsync(UserSearchRequest request, CancellationToken cancellationToken) =>
        (await users.SearchAsync(request.MapToCriteria(), cancellationToken)).MapToPage(request.MapToCriteria());

    public async Task<UserDetailsResponse?> FindAsync(Guid userId, CancellationToken cancellationToken) =>
        await users.FindAsync(userId, cancellationToken) is { } user ? await detailsReader.ReadAsync(user, cancellationToken) : null;

    public async Task<UserDetailsResponse> ApplyAsync(Guid userId, Guid actorUserId, AccountAction action, AccountActionRequest request, CancellationToken cancellationToken)
    {
        var user = await lookup.RequireAsync(userId, cancellationToken);
        user.EnsureNotSelf(actorUserId);
        await statusChanger.ChangeAsync(user, action, request.Reason, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await detailsReader.ReadAsync(user, cancellationToken);
    }

    public async Task<UserDetailsResponse> RevokeSessionAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken)
    {
        var session = await sessions.FindAsync(sessionId, cancellationToken);
        if (session is null || session.UserId != userId) throw IdentityErrors.NotFound("session");
        await limiter.RevokeAsync(session, timeProvider.GetUtcNow(), "Revoked by an administrator", cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await detailsReader.ReadAsync(await lookup.RequireAsync(userId, cancellationToken), cancellationToken);
    }

    public async Task<UserDetailsResponse> RevokeAllSessionsAsync(Guid userId, CancellationToken cancellationToken)
    {
        var user = await lookup.RequireAsync(userId, cancellationToken);
        await limiter.RevokeAllAsync(userId, null, timeProvider.GetUtcNow(), cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await detailsReader.ReadAsync(user, cancellationToken);
    }
}
