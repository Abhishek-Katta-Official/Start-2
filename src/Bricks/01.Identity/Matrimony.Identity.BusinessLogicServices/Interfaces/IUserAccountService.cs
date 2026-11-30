using Matrimony.Identity.DTOs.Responses;

namespace Matrimony.Identity.BusinessLogicServices.Interfaces;

public interface IUserAccountService
{
    Task<UserAccountResponse> CreateAsync(CancellationToken cancellationToken);

    Task<UserAccountResponse?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<UserAccountResponse>> ListAsync(CancellationToken cancellationToken);

    Task<UserAccountStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken);
}
