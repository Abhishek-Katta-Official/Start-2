using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Values;

namespace Matrimony.Member.Domain.Rules;

public static class ManagerAccessRules
{
    private static readonly ManagerFlags NoFlags = new(false, false, false, false);

    public static void EnsureCanInvite(LinkActor actor, IReadOnlyList<MemberUser> links, ManagerRelationship relationship, ManagerFlags requested)
    {
        if (actor.HasFullControl) return;
        EnsureWithinOwnAccess(actor, NoFlags, requested);
        if (relationship == ManagerRelationship.Self && (!actor.IsPrimary || links.Any(link => link.IsSelf && link.IsActive))) throw LinkErrors.OwnLinkProtected();
    }

    public static void EnsureCanChange(LinkActor actor, MemberUser link, ManagerRelationship relationship, ManagerFlags requested)
    {
        if (actor.HasFullControl) return;
        EnsureNotOwnLink(actor, link);
        if (relationship == ManagerRelationship.Self) throw LinkErrors.OwnLinkProtected();
        EnsureWithinOwnAccess(actor, link.ReadFlags(), requested);
    }

    public static void EnsureCanRevoke(LinkActor actor, MemberUser link) => EnsureNotOwnLink(actor, link);

    private static void EnsureNotOwnLink(LinkActor actor, MemberUser link)
    {
        if (link.IsSelf && !actor.HasFullControl) throw LinkErrors.OwnLinkProtected();
    }

    private static void EnsureWithinOwnAccess(LinkActor actor, ManagerFlags current, ManagerFlags requested)
    {
        var raisesMembership = requested.CanManageMembership && !current.CanManageMembership && !actor.Access.HoldsScope(MemberAccessScope.Membership);
        var raisesProfile = requested.CanEditProfile && !current.CanEditProfile && !actor.Access.HoldsScope(MemberAccessScope.Profile);
        var raisesPrimary = requested.IsPrimary && !current.IsPrimary && !actor.IsPrimary;
        if (raisesMembership || raisesProfile || raisesPrimary) throw LinkErrors.GrantBeyondOwnAccess();
    }
}
