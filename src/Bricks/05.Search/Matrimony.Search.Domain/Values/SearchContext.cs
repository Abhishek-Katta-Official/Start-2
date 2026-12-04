using Matrimony.Search.Domain.Enums;
using Matrimony.SharedKernel.Authorization;

namespace Matrimony.Search.Domain.Values;

public sealed record SearchContext(Guid ActorUserId, Guid? MemberUserId, SearchActorKind ActorKind, StaffScope Scope, Guid? TenantId, Guid? BranchId, string? MemberGender = null)
{
    public bool IsMemberContext => MemberUserId.HasValue;

    public bool IsStaffActor => ActorKind is SearchActorKind.Matchmaker or SearchActorKind.Staff;

    public Guid RequireMember() => MemberUserId ?? throw new InvalidOperationException("This search has no member context.");
}
