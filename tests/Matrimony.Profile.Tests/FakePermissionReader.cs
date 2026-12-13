using Matrimony.SharedKernel.Authorization;

namespace Matrimony.Profile.Tests;

public sealed class FakePermissionReader(params string[] grantedCodes) : IPermissionReader
{
    public int Calls { get; private set; }

    public Task<bool> HasPermissionAsync(Guid userId, string permissionCode, CancellationToken cancellationToken)
    {
        Calls++;
        return Task.FromResult(grantedCodes.Contains(permissionCode));
    }
}
