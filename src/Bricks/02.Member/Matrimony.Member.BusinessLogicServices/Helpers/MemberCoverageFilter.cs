using Matrimony.Member.Domain.Entities;

namespace Matrimony.Member.BusinessLogicServices.Helpers;

public sealed class MemberCoverageFilter(MemberStaffScopeChecker staffScope)
{
    public async Task<IReadOnlyList<MemberAccount>> KeepCoveredAsync(Guid actorUserId, IReadOnlyList<MemberAccount> members, CancellationToken cancellationToken)
    {
        var covered = new List<MemberAccount>();
        foreach (var member in members)
            if (await staffScope.CoversAsync(actorUserId, member.Id, cancellationToken)) covered.Add(member);
        return covered;
    }
}
