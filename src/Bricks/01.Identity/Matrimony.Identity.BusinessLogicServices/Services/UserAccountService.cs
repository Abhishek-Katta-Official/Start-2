using Matrimony.Identity.BusinessLogicServices.Helpers;
using Matrimony.Identity.BusinessLogicServices.Interfaces;
using Matrimony.Identity.BusinessLogicServices.Mappers;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.Domain.Rules;
using Matrimony.Identity.DTOs.Requests;
using Matrimony.Identity.DTOs.Responses;

namespace Matrimony.Identity.BusinessLogicServices.Services;

public sealed class UserAccountService(IUserAccountRepository repository, UserAccountRegistrar registrar, DependentAccountRegistrar dependents, CredentialLookup credentials, IIdentityUnitOfWork unitOfWork) : IUserAccountService
{
    public async Task<CurrentUserResponse?> FindCurrentAsync(Guid userId, CancellationToken cancellationToken) =>
        (await repository.FindAsync(userId, cancellationToken))?.MapToCurrentUser(await credentials.HasPasswordAsync(userId, cancellationToken));

    public async Task<UserAccountResponse?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        (await repository.FindAsync(id, cancellationToken))?.MapToResponse();

    public async Task<IReadOnlyList<UserAccountResponse>> ListAsync(CancellationToken cancellationToken) =>
        (await repository.ListAsync(cancellationToken)).Select(user => user.MapToResponse()).ToList();

    public async Task<RegisteredUserResponse> RegisterAsync(RegisterUserRequest request, CancellationToken cancellationToken)
    {
        WalkInRegistrationRules.EnsureMemberOnly(request.RoleCode, request.TenantId, request.BranchId);
        var (user, isNewUser) = await registrar.FindOrRegisterByPhoneAsync(PhoneNumberNormalizer.Normalize(request.PhoneNumber), cancellationToken);
        if (!isNewUser) WalkInRegistrationRules.EnsureExistingIsMember(user.Role);
        user.ChangeDisplayName(isNewUser ? request.DisplayName : user.DisplayName);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return (user, !isNewUser).MapToRegistered();
    }

    public async Task<RegisteredUserResponse> RegisterDependentAsync(Guid managerUserId, RegisterDependentRequest request, CancellationToken cancellationToken)
    {
        var user = await dependents.CreateUnclaimedAsync(managerUserId, request.DisplayName, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return (user, false).MapToRegistered();
    }

    public async Task<UserAccountStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        (await repository.ListAsync(cancellationToken)).MapToStatistics().MapToResponse();
}
