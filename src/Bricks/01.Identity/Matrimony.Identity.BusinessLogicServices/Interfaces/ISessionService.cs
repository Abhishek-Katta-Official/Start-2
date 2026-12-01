using Matrimony.Identity.DTOs.Requests;
using Matrimony.Identity.DTOs.Responses;

namespace Matrimony.Identity.BusinessLogicServices.Interfaces;

public interface ISessionService
{
    Task<SessionResponse> RefreshAsync(string? refreshToken, ClientDevice device, CancellationToken cancellationToken);

    Task<AcceptedResponse> SignOutAsync(Guid userId, Guid? sessionId, CancellationToken cancellationToken);

    Task<AcceptedResponse> SignOutEverywhereAsync(Guid userId, CancellationToken cancellationToken);

    Task<IReadOnlyList<SessionInfoResponse>> ListAsync(Guid userId, Guid? currentSessionId, CancellationToken cancellationToken);

    Task<IReadOnlyList<SessionInfoResponse>> RevokeAsync(Guid userId, Guid sessionId, Guid? currentSessionId, CancellationToken cancellationToken);
}
