using Matrimony.Identity.BusinessLogicServices.Helpers;
using Matrimony.Identity.BusinessLogicServices.Interfaces;
using Matrimony.Identity.BusinessLogicServices.Mappers;
using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.DTOs.Requests;
using Matrimony.Identity.DTOs.Responses;
using Matrimony.SharedKernel;

namespace Matrimony.Identity.BusinessLogicServices.Services;

public sealed class UserAdministrationService(IUserAccountRepository repository) : IUserAdministrationService
{
    public Task<UserAccountResponse> ChangeRoleAsync(Guid userId, Guid actorUserId, ChangeUserRoleRequest request, CancellationToken cancellationToken) =>
        UpdateAsync(userId, actorUserId, user => user.ChangeRole(EnumReader.Read<UserRole>(request.Role, "Role")), cancellationToken);

    public Task<UserAccountResponse> ChangeStatusAsync(Guid userId, Guid actorUserId, ChangeUserStatusRequest request, CancellationToken cancellationToken) =>
        UpdateAsync(userId, actorUserId, user => user.ChangeStatus(EnumReader.Read<UserAccountStatus>(request.Status, "Status")), cancellationToken);

    private async Task<UserAccountResponse> UpdateAsync(Guid userId, Guid actorUserId, Action<UserAccount> change, CancellationToken cancellationToken)
    {
        var user = await repository.RequireAsync(userId, cancellationToken);
        user.EnsureNotSelf(actorUserId);
        change(user);
        await repository.SaveChangesAsync(cancellationToken);
        return user.MapToResponse();
    }
}
