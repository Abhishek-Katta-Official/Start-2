using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Rules;
using Matrimony.Search.Domain.Values;
using Matrimony.SharedKernel.Authorization;
using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel.Search;

namespace Matrimony.Search.BusinessLogicServices.Helpers;

public sealed class SearchContextResolver(SearchPermissionGuard permissions, IStaffScopeReader scopes, IMemberAccessReader memberAccess, IMemberPlacementReader placements, ISearchCandidateSource candidates)
{
    public async Task<SearchContext> ResolveAsync(SearchTarget target, CancellationToken cancellationToken) =>
        target.MemberUserId is not { } memberUserId ? await ResolveStaffAsync(target.ActorUserId, cancellationToken)
        : await ResolveMemberAsync(target, memberUserId, await ResolveKindAsync(target, memberUserId, cancellationToken), cancellationToken);

    public async Task<SearchContext> ResolveSystemAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        await ResolveMemberAsync(SearchTarget.Mine(memberUserId), memberUserId, SearchActorKind.System, cancellationToken);

    private async Task<SearchContext> ResolveStaffAsync(Guid actorUserId, CancellationToken cancellationToken)
    {
        if (!await permissions.HasPermissionAsync(actorUserId, SearchPermissions.TenantExecute, cancellationToken)) throw SearchErrors.Forbidden();
        var scope = await scopes.ReadAsync(actorUserId, cancellationToken);
        return new SearchContext(actorUserId, null, SearchActorKind.Staff, scope, scope.DefaultTenantId, scope.DefaultBranchId);
    }

    private async Task<SearchContext> ResolveMemberAsync(SearchTarget target, Guid memberUserId, SearchActorKind kind, CancellationToken cancellationToken)
    {
        var snapshot = await candidates.FindAsync(memberUserId, cancellationToken);
        if (kind is SearchActorKind.Member or SearchActorKind.Delegate or SearchActorKind.System && snapshot?.ProfileStatus != CandidateDiscoverability.PublishedStatus) throw SearchErrors.ProfileNotPublished();
        var placement = await placements.ReadAsync(memberUserId, cancellationToken);
        return new SearchContext(target.ActorUserId, memberUserId, kind, StaffScope.None, placement.TenantId, placement.BranchId, snapshot?.Gender);
    }

    private async Task<SearchActorKind> ResolveKindAsync(SearchTarget target, Guid memberUserId, CancellationToken cancellationToken) =>
        target.ActorUserId == memberUserId ? SearchActorKind.Member
        : target.IsStaffCaller && await CoversMemberAsync(target.ActorUserId, memberUserId, cancellationToken) ? SearchActorKind.Matchmaker
        : !target.IsStaffCaller && await memberAccess.CanActForAsync(target.ActorUserId, memberUserId, MemberAccessArea.Profile, cancellationToken) ? SearchActorKind.Delegate
        : throw SearchErrors.Forbidden();

    private async Task<bool> CoversMemberAsync(Guid staffUserId, Guid memberUserId, CancellationToken cancellationToken)
    {
        var scope = await scopes.ReadAsync(staffUserId, cancellationToken);
        var placement = scope.IsPlatformWide ? MemberPlacement.None : await placements.ReadAsync(memberUserId, cancellationToken);
        var isCovered = scope.IsPlatformWide || (placement.TenantId is { } tenantId && scope.CoversBranch(tenantId, placement.BranchId));
        return isCovered && await permissions.HasPermissionAsync(staffUserId, SearchPermissions.MatchmakerExecute, cancellationToken);
    }
}
