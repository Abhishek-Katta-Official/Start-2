using Matrimony.Search.Domain.Rules;
using Matrimony.Search.Domain.Values;
using Matrimony.SharedKernel.Authorization;

namespace Matrimony.Search.BusinessLogicServices.Helpers;

public sealed class SearchPermissionGuard(IPermissionReader permissions)
{
    public async Task<bool> CanAsync(SearchContext context, string permissionCode, CancellationToken cancellationToken) =>
        !context.IsStaffActor || await permissions.HasPermissionAsync(context.ActorUserId, permissionCode, cancellationToken);

    public async Task EnsureAsync(SearchContext context, string permissionCode, CancellationToken cancellationToken)
    {
        if (!await CanAsync(context, permissionCode, cancellationToken)) throw SearchErrors.Forbidden();
    }

    public Task<bool> HasPermissionAsync(Guid userId, string permissionCode, CancellationToken cancellationToken) =>
        permissions.HasPermissionAsync(userId, permissionCode, cancellationToken);
}
