using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;

namespace Matrimony.Member.Domain.Values;

public sealed record LinkActor(MemberAccess Access, bool IsPrimary)
{
    public bool HasFullControl => Access.IsStaffInScope || Access.HoldsScope(MemberAccessScope.FullManagement);

    public static LinkActor From(MemberAccess access, Guid actorUserId, IReadOnlyList<MemberUser> links) =>
        new(access, links.Any(link => link.IdentityUserId == actorUserId && link.IsActive && link.IsPrimary));
}
