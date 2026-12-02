using Matrimony.Member.Domain.Entities;

namespace Matrimony.Member.Domain.Rules;

public static class MemberLinkRules
{
    public static void ReleaseOtherPrimaries(IEnumerable<MemberUser> links, Guid keptLinkId)
    {
        foreach (var link in links.Where(link => link.Id != keptLinkId && link.IsActive && link.IsPrimary)) link.ReleasePrimary();
    }

    public static void KeepSinglePrimary(IEnumerable<MemberUser> links, MemberUser link)
    {
        if (link.IsActive && link.IsPrimary) ReleaseOtherPrimaries(links, link.Id);
    }

    public static void EnsurePrimaryRemains(IReadOnlyList<MemberUser> links, MemberUser changing, bool staysPrimary)
    {
        var losesPrimary = changing.IsActive && changing.IsPrimary && !staysPrimary;
        if (losesPrimary && !links.Any(other => other.Id != changing.Id && other.IsActive && other.IsPrimary)) throw LinkErrors.LastPrimaryManager();
    }

    public static void EnsureNotLinked(IReadOnlyList<MemberUser> links, Guid identityUserId)
    {
        if (links.Any(link => link.IdentityUserId == identityUserId && link.Status != Enums.MemberUserStatus.Revoked)) throw LinkErrors.AlreadyLinked();
    }
}
