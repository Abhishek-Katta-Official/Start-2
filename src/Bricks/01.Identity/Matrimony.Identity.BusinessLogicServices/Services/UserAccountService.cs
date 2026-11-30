using Matrimony.Identity.BusinessLogicServices.Interfaces;
using Matrimony.Identity.BusinessLogicServices.Mappers;
using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.DTOs.Responses;
using Matrimony.Identity.Models.ValueObjects;

namespace Matrimony.Identity.BusinessLogicServices.Services;

public sealed class UserAccountService(IUserAccountRepository repository) : IUserAccountService
{
    public async Task<CurrentUserResponse?> FindCurrentAsync(Guid userId, CancellationToken cancellationToken)
    {
        var user = await repository.FindAsync(userId, cancellationToken);
        return user?.MapToCurrentUser();
    }

    public async Task<UserAccountResponse?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        var user = await repository.FindAsync(id, cancellationToken);
        return user?.MapToResponse();
    }

    public async Task<IReadOnlyList<UserAccountResponse>> ListAsync(CancellationToken cancellationToken)
    {
        var users = await repository.ListAsync(cancellationToken);
        return users.Select(user => user.MapToResponse()).ToList();
    }

    public async Task<UserAccountStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken)
    {
        var users = await repository.ListAsync(cancellationToken);
        var statistics = new UserAccountStatistics(
            users.Count,
            users.Count(user => user.Status == UserAccountStatus.Active),
            users.Count(user => user.Status == UserAccountStatus.Locked));
        return statistics.MapToResponse();
    }
}
