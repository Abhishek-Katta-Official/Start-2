using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Identity.Api.Authorization;

public static class MemberAccessRequirementParser
{
    public static MemberAccessRequirement? Parse(string policyName)
    {
        var parts = policyName.StartsWith(AuthorizationPolicies.MemberAccessPrefix, StringComparison.Ordinal)
            ? policyName[AuthorizationPolicies.MemberAccessPrefix.Length..].Split(':', 2)
            : [];
        return parts.Length == 2 && Enum.TryParse<MemberAccessArea>(parts[0], out var area) ? new MemberAccessRequirement(parts[1], area) : null;
    }
}
