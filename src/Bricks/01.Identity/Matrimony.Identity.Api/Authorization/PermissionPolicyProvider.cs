using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace Matrimony.Identity.Api.Authorization;

public sealed class PermissionPolicyProvider(IOptions<AuthorizationOptions> options) : DefaultAuthorizationPolicyProvider(options)
{
    public override async Task<AuthorizationPolicy?> GetPolicyAsync(string policyName) =>
        policyName.StartsWith(AuthorizationPolicies.PermissionPrefix, StringComparison.Ordinal)
            ? new AuthorizationPolicyBuilder().RequireAuthenticatedUser().AddRequirements(new PermissionRequirement(policyName[AuthorizationPolicies.PermissionPrefix.Length..])).Build()
            : await base.GetPolicyAsync(policyName);
}
