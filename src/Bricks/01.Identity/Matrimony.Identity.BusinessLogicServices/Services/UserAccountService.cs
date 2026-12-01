using Matrimony.Identity.BusinessLogicServices.Helpers;
using Matrimony.Identity.BusinessLogicServices.Interfaces;
using Matrimony.Identity.BusinessLogicServices.Mappers;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.DTOs.Requests;
using Matrimony.Identity.DTOs.Responses;

namespace Matrimony.Identity.BusinessLogicServices.Services;

public sealed class UserAccountService(IUserAccountRepository repository) : IUserAccountService
{
    public async Task<CurrentUserResponse?> FindCurrentAsync(Guid userId, CancellationToken cancellationToken) =>
        (await repository.FindAsync(userId, cancellationToken))?.MapToCurrentUser();

    public async Task<UserAccountResponse?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        (await repository.FindAsync(id, cancellationToken))?.MapToResponse();

    public async Task<IReadOnlyList<UserAccountResponse>> ListAsync(CancellationToken cancellationToken) =>
        (await repository.ListAsync(cancellationToken)).Select(user => user.MapToResponse()).ToList();

    public async Task<RegisteredUserResponse> RegisterAsync(RegisterUserRequest request, CancellationToken cancellationToken) =>
        (await repository.FindOrRegisterAsync(PhoneNumberNormalizer.Normalize(request.PhoneNumber), cancellationToken)).MapToRegistered();

    public async Task<UserAccountStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        (await repository.ListAsync(cancellationToken)).MapToStatistics().MapToResponse();
}
