using Matrimony.Identity.DTOs.Requests;
using Matrimony.Identity.DTOs.Responses;

namespace Matrimony.Identity.BusinessLogicServices.Interfaces;

public interface IUserAdministrationService
{
    Task<UserAccountResponse> ChangeRoleAsync(Guid userId, Guid actorUserId, ChangeUserRoleRequest request, CancellationToken cancellationToken);

    Task<UserAccountResponse> ChangeStatusAsync(Guid userId, Guid actorUserId, ChangeUserStatusRequest request, CancellationToken cancellationToken);
}
