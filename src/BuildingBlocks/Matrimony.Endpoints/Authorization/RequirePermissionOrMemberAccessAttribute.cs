using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Members;
using Microsoft.AspNetCore.Authorization;

namespace Matrimony.Endpoints.Authorization;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public sealed class RequirePermissionOrMemberAccessAttribute(string permissionCode, MemberAccessArea area)
    : AuthorizeAttribute(AuthorizationPolicies.PermissionOrMemberAccess(permissionCode, area))
{
    public string PermissionCode { get; } = permissionCode;

    public MemberAccessArea Area { get; } = area;
}
