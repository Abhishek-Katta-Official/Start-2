namespace Matrimony.SharedKernel.Matchmaking;

public static class MatchmakerDelegationReaderExtensions
{
    public const string PermissionMissingCode = "matchmaker.permission_missing";

    public static async Task RequireAsync(this IMatchmakerDelegationReader delegations, Guid staffUserId, Guid memberUserId, string action, CancellationToken cancellationToken)
    {
        if (!await delegations.AllowsAsync(staffUserId, memberUserId, action, cancellationToken))
            throw new BusinessRuleException(PermissionMissingCode, "The member has not given you permission for this. Ask them first, then try again.");
    }
}
