using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Rules;
using Matrimony.Member.Domain.Values;

namespace Matrimony.Member.BusinessLogicServices.Helpers;

public sealed class MemberAccessGuard(MemberLookup lookup, MemberAccessResolver resolver)
{
    public async Task<GuardedMember> RequireAsync(Guid actorUserId, Guid memberId, MemberOperation operation, CancellationToken cancellationToken)
    {
        var member = operation == MemberOperation.View
            ? await lookup.ResolveForReadAsync(memberId, cancellationToken)
            : await lookup.RequireAsync(memberId, cancellationToken);
        return await EnsureAsync(actorUserId, member, operation, cancellationToken);
    }

    public async Task<GuardedMember> EnsureAsync(Guid actorUserId, MemberAccount member, MemberOperation operation, CancellationToken cancellationToken)
    {
        var access = await resolver.ResolveAsync(actorUserId, member, cancellationToken);
        if (!access.Allows(operation)) throw MemberErrors.Forbidden();
        return new GuardedMember(member, access);
    }
}
