using Matrimony.Interest.BusinessLogicServices.Helpers;
using Matrimony.Interest.BusinessLogicServices.Interfaces;
using Matrimony.Interest.BusinessLogicServices.Mappers;
using Matrimony.Interest.Domain.Rules;
using Matrimony.Interest.Domain.Values;
using Matrimony.Interest.DTOs.Responses;

namespace Matrimony.Interest.BusinessLogicServices.Services;

public sealed class InterestService(
    InterestAccessGuard access,
    InterestSafetyEnforcer safety,
    IInterestMaintenanceService maintenance,
    InterestInboxReader inbox,
    InterestSummaryReader summaries,
    InterestPolicyReader policies,
    InterestLoader loader,
    InterestResponseBuilder responses) : IInterestService
{
    public async Task<InterestInboxResponse> ListInboxAsync(InterestActor actor, CancellationToken cancellationToken)
    {
        await PrepareAsync(actor, InterestPermissions.ViewReceived, cancellationToken);
        return await inbox.ReadAsync(actor.MemberUserId, cancellationToken);
    }

    public async Task<InterestPageResponse> ListAsync(InterestActor actor, string? direction, string? status, int? page, int? pageSize, CancellationToken cancellationToken)
    {
        await PrepareAsync(actor, InterestPermissions.ViewSent, cancellationToken);
        return await inbox.ReadPageAsync(InterestListQueryFactory.Create(actor.MemberUserId, direction, status, page, pageSize), Math.Max(page ?? 1, 1), cancellationToken);
    }

    public async Task<InterestSummaryResponse> SummarizeAsync(InterestActor actor, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(actor, InterestPermissions.ViewReceived, cancellationToken);
        return await summaries.ReadAsync(actor.MemberUserId, (await policies.ReadForMemberAsync(actor.MemberUserId, cancellationToken)).Settings, cancellationToken);
    }

    public async Task<InterestDetailResponse> FindAsync(InterestActor actor, Guid interestId, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(actor, InterestPermissions.ViewDetail, cancellationToken);
        return await responses.BuildDetailAsync(await loader.RequireForMemberAsync(interestId, actor.MemberUserId, cancellationToken), actor.MemberUserId, cancellationToken);
    }

    public async Task<IReadOnlyList<InterestHistoryResponse>> ListHistoryAsync(InterestActor actor, Guid interestId, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(actor, InterestPermissions.HistoryView, cancellationToken);
        return (await loader.RequireForMemberAsync(interestId, actor.MemberUserId, cancellationToken)).MapToHistory(actor.MemberUserId);
    }

    private async Task PrepareAsync(InterestActor actor, string staffPermission, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(actor, staffPermission, cancellationToken);
        await safety.EnforceForMemberAsync(actor.MemberUserId, cancellationToken);
        await maintenance.ExpireDueAsync(cancellationToken);
    }
}
