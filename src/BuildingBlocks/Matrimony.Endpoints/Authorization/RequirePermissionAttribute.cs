using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;

namespace Matrimony.Endpoints.Authorization;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public sealed class RequirePermissionAttribute(string permissionCode) : AuthorizeAttribute(AuthorizationPolicies.Permission(permissionCode))
{
    public string PermissionCode { get; } = permissionCode;
}
