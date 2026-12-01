namespace Matrimony.SharedKernel.Authorization;

public interface IPermissionReader
{
    Task<bool> HasPermissionAsync(Guid userId, string permissionCode, CancellationToken cancellationToken);
}
