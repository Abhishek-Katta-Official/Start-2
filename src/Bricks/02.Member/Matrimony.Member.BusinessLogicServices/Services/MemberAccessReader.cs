using Matrimony.Member.BusinessLogicServices.Helpers;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Domain.Rules;
using Matrimony.SharedKernel.Directory;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Member.BusinessLogicServices.Services;

public sealed class MemberAccessReader(IMemberAccountRepository accounts, MemberAccessResolver resolver, IUserDirectory users) : IMemberAccessReader
{
    public async Task<bool> CanActForAsync(Guid actorUserId, Guid memberUserId, MemberAccessArea area, CancellationToken cancellationToken)
    {
        if (actorUserId == memberUserId) return true;
        if (area == MemberAccessArea.Communication && await users.IsStaffAsync(actorUserId, cancellationToken)) return false;
        var member = await accounts.FindByUserAsync(memberUserId, cancellationToken);
        return member is { IsTerminal: false } && (await resolver.ResolveAsync(actorUserId, member, cancellationToken)).HoldsScope(AccessScopeRules.ForArea(area));
    }
}
