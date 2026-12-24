using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Domain.Rules;
using Matrimony.Member.Domain.Values;
using Matrimony.Member.DTOs.Requests;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Directory;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Member.BusinessLogicServices.Helpers;

public sealed class MemberGrantWriter(IMemberAccessGrantRepository grants, IUserDirectory users)
{
    public async Task<MemberAccessGrant> GrantAsync(GuardedMember guarded, GrantAccessRequest request, ChangeContext context, CancellationToken cancellationToken)
    {
        var scope = EnumReader.Read<MemberAccessScope>(request.AccessScope, "Access scope");
        await EnsureGrantableAsync(guarded.Access, scope, context.ActorUserId, request.IdentityUserId, cancellationToken);
        var grant = grants.Add(MemberAccessGrant.Grant(guarded.Member.Id, request.IdentityUserId, scope, request.ExpiresOn, request.Reason, context));
        guarded.Member.RecordEvent(MemberEventTypes.MemberAccessGranted, context, request.IdentityUserId, ("scope", scope.ToString()), ("expiresOn", request.ExpiresOn?.ToString("O")));
        return grant;
    }

    public MemberAccessGrant Revoke(MemberAccount member, MemberAccessGrant grant, ChangeContext context)
    {
        grant.Revoke(context);
        member.RecordEvent(MemberEventTypes.MemberAccessRevoked, context, grant.IdentityUserId, ("scope", grant.AccessScope.ToString()));
        return grant;
    }

    private async Task EnsureGrantableAsync(MemberAccess access, MemberAccessScope scope, Guid? actorUserId, Guid identityUserId, CancellationToken cancellationToken)
    {
        StaffAccessRules.EnsureCanGrant(access, scope);
        if (!await users.ExistsAsync(identityUserId, cancellationToken)) throw new BusinessRuleException("member.user_not_found", "The person to grant access to has no account.");
        StaffAccessRules.EnsureRecipient(access, actorUserId, identityUserId, await users.IsStaffAsync(identityUserId, cancellationToken));
    }
}
