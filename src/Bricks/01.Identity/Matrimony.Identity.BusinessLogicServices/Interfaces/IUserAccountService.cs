using Matrimony.Identity.DTOs.Requests;
using Matrimony.Identity.DTOs.Responses;

namespace Matrimony.Identity.BusinessLogicServices.Interfaces;

public interface IUserAccountService
{
    Task<CurrentUserResponse?> FindCurrentAsync(Guid userId, CancellationToken cancellationToken);

    Task<UserAccountResponse?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<UserAccountResponse>> ListAsync(CancellationToken cancellationToken);

    Task<RegisteredUserResponse> RegisterAsync(RegisterUserRequest request, CancellationToken cancellationToken);

    Task<RegisteredUserResponse> RegisterDependentAsync(Guid managerUserId, RegisterDependentRequest request, CancellationToken cancellationToken);

    Task<UserAccountStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken);
}
