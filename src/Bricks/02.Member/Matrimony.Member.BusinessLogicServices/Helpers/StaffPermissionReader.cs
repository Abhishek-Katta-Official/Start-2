using Matrimony.Member.Domain.Rules;
using Matrimony.SharedKernel.Authorization;

namespace Matrimony.Member.BusinessLogicServices.Helpers;

public sealed class StaffPermissionReader(IPermissionReader reader)
{
    private static readonly string[] Codes = typeof(MemberPermissions).GetFields().Select(field => (string)field.GetValue(null)!).ToArray();

    public async Task<IReadOnlySet<string>> ReadAsync(Guid actorUserId, CancellationToken cancellationToken)
    {
        var granted = new HashSet<string>();
        foreach (var code in Codes)
        {
            if (await HasAsync(actorUserId, code, cancellationToken)) granted.Add(code);
        }
        return granted;
    }

    public async Task<bool> HasAsync(Guid actorUserId, string permissionCode, CancellationToken cancellationToken) =>
        actorUserId == MemberActors.System || await reader.HasPermissionAsync(actorUserId, permissionCode, cancellationToken);
}
