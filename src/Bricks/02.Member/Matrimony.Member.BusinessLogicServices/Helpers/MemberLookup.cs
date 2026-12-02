using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Domain.Rules;

namespace Matrimony.Member.BusinessLogicServices.Helpers;

public sealed class MemberLookup(IMemberAccountRepository accounts)
{
    public async Task<MemberAccount> RequireAsync(Guid memberId, CancellationToken cancellationToken) =>
        await accounts.FindAsync(memberId, cancellationToken) ?? throw MemberErrors.NotFound();

    public async Task<MemberAccount> ResolveForReadAsync(Guid memberId, CancellationToken cancellationToken)
    {
        var member = await RequireAsync(memberId, cancellationToken);
        return member.MergedIntoMemberId is { } targetId ? await RequireAsync(targetId, cancellationToken) : member;
    }

    public async Task<MemberAccount> RequireByUserAsync(Guid userId, CancellationToken cancellationToken) =>
        await accounts.FindByUserAsync(userId, cancellationToken) ?? throw MemberErrors.NotStarted();

    public async Task<MemberAccount> RequireByNumberAsync(string memberNumber, CancellationToken cancellationToken) =>
        await accounts.FindByNumberAsync(memberNumber, cancellationToken) ?? throw MemberErrors.NotFound();
}
