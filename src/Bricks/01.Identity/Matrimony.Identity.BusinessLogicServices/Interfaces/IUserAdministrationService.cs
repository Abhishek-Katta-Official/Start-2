using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.DTOs.Requests;
using Matrimony.Identity.DTOs.Responses;

namespace Matrimony.Identity.BusinessLogicServices.Interfaces;

public interface IUserAdministrationService
{
    Task<UserPageResponse> SearchAsync(UserSearchRequest request, CancellationToken cancellationToken);

    Task<UserDetailsResponse?> FindAsync(Guid userId, CancellationToken cancellationToken);

    Task<UserDetailsResponse> ApplyAsync(Guid userId, Guid actorUserId, AccountAction action, AccountActionRequest request, CancellationToken cancellationToken);

    Task<UserDetailsResponse> RevokeSessionAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken);

    Task<UserDetailsResponse> RevokeAllSessionsAsync(Guid userId, CancellationToken cancellationToken);
}
