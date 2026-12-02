using Matrimony.Member.Domain.Entities;

namespace Matrimony.Member.Domain.Values;

public sealed record GuardedMember(MemberAccount Member, MemberAccess Access);
