using Matrimony.Identity.BusinessLogicServices.Mappers;
using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.DTOs.Responses;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public sealed class UserDetailsReader(IUserContactRepository contacts, IUserSessionRepository sessions, ILoginAttemptRepository attempts, CredentialLookup credentials, AccessReader accessReader, TimeProvider timeProvider)
{
    public async Task<UserDetailsResponse> ReadAsync(UserAccount user, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var access = await accessReader.ReadAsync(user.Id, cancellationToken);
        return new UserDetailsResponse(
            user.MapToSummary(), user.StatusReason, user.LockedUntil, user.FailedLoginCount, await credentials.HasPasswordAsync(user.Id, cancellationToken),
            (await contacts.ListByUserAsync(user.Id, cancellationToken)).MapToResponses(true),
            access.Roles, access.Overrides, access.TenantAccess,
            (await sessions.ListByUserAsync(user.Id, cancellationToken)).MapToInfos(null, now),
            (await attempts.ListByUserAsync(user.Id, 20, cancellationToken)).Select(attempt => attempt.MapToResponse()).ToList());
    }
}
