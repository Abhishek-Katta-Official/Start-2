using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Domain.Rules;
using Matrimony.Member.Domain.Values;
using Matrimony.Member.DTOs.Requests;

namespace Matrimony.Member.BusinessLogicServices.Helpers;

public sealed class MemberStartFlow(
    IMemberAccountRepository accounts,
    LegacyRegistrationPlanner planner,
    MemberRegistrar registrar,
    MemberAccessGuard guard,
    MemberBureauSync bureauSync,
    MemberBureauWriter bureau,
    MemberLifecycleChanger lifecycle,
    MemberLookup lookup,
    MemberMatchmakerLink matchmakers,
    MemberClock clock)
{
    public async Task<MemberAccount> StartAsync(Guid actorUserId, Guid userId, ProfileFor profileFor, CancellationToken cancellationToken)
    {
        var existing = await accounts.FindByUserAsync(userId, cancellationToken);
        if (existing is null) return await registrar.RegisterAsync(await planner.PlanAsync(actorUserId, userId, profileFor, cancellationToken), clock.For(actorUserId), cancellationToken);
        await EnsureCanChangeAsync(actorUserId, existing, MemberOperation.Update, cancellationToken);
        existing.ChangeProfileFor(profileFor);
        return existing;
    }

    public async Task<MemberAccount> ChoosePathAsync(Guid userId, MatchmakingPath path, CancellationToken cancellationToken)
    {
        var member = await lookup.RequireByUserAsync(userId, cancellationToken);
        member.ChoosePath(path);
        if (member.BranchId is null) await bureau.LeaveBranchAsync(member, clock.For(userId), cancellationToken);
        return member;
    }

    public async Task<MemberAccount> AssignBureauAsync(Guid actorUserId, Guid userId, AssignBureauRequest request, CancellationToken cancellationToken)
    {
        var member = await lookup.RequireByUserAsync(userId, cancellationToken);
        await EnsureCanChangeAsync(actorUserId, member, MemberOperation.AssignBranch, cancellationToken);
        await matchmakers.EnsureAssignableAsync(actorUserId, member, request, cancellationToken);
        member.AssignBureau(request.BranchId, request.MatchmakerId);
        await bureauSync.SyncAsync(member, request.BranchId, clock.For(actorUserId), cancellationToken);
        return member;
    }

    public async Task<MemberAccount> ChangeStatusAsync(Guid actorUserId, MemberAccount member, MemberAccountStatus target, CancellationToken cancellationToken)
    {
        var action = LegacyStatusMapping.ActionTowards(member.Status, target);
        await guard.EnsureAsync(actorUserId, member, MemberOperationPolicy.ForLifecycle(action, member.Status), cancellationToken);
        lifecycle.Apply(member, action, new StatusReason("STAFF_UPDATE", "Changed from the member editor"), clock.For(actorUserId));
        return member;
    }

    private async Task EnsureCanChangeAsync(Guid actorUserId, MemberAccount member, MemberOperation operation, CancellationToken cancellationToken)
    {
        if (actorUserId != member.UserId) await guard.EnsureAsync(actorUserId, member, operation, cancellationToken);
    }
}
