using Matrimony.Matching.BusinessLogicServices.Helpers;
using Matrimony.Matching.BusinessLogicServices.Interfaces;
using Matrimony.Matching.BusinessLogicServices.Mappers;
using Matrimony.Matching.Domain.Repositories;
using Matrimony.Matching.DTOs.Responses;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Authorization;
using Matrimony.SharedKernel.Extensions;
using Matrimony.SharedKernel.Matching;
using Matrimony.SharedKernel.Verification;

namespace Matrimony.Matching.BusinessLogicServices.Services;

public sealed class MatchRecommendationService(
    IMatchProfileSource profiles,
    DailyRecommendationRefresher refresher,
    IMatchRecommendationRepository recommendations,
    MatchPrivacyGuard privacy,
    MatchMemberStatusFilter memberStatus,
    StaffMemberGuard staffGuard,
    IVerificationStatusReader verification,
    TimeProvider timeProvider) : IMatchRecommendationService
{
    public async Task<IReadOnlyList<MatchRecommendationResponse>> ListTodayAsync(Guid memberUserId, CancellationToken cancellationToken)
    {
        var member = await profiles.RequirePublishedAsync(memberUserId, cancellationToken);
        await refresher.EnsureFreshAsync(member, cancellationToken);
        return await ListCardsAsync(memberUserId, cancellationToken);
    }

    public async Task<IReadOnlyList<MatchRecommendationResponse>> ListTodayForStaffAsync(Guid staffUserId, Guid memberUserId, CancellationToken cancellationToken)
    {
        await staffGuard.RequireAsync(staffUserId, memberUserId, "MATCHING.RECOMMENDATION.VIEW", cancellationToken);
        return await ListTodayAsync(memberUserId, cancellationToken);
    }

    public async Task<IReadOnlyList<MatchRecommendationResponse>> DismissAsync(Guid memberUserId, Guid candidateUserId, CancellationToken cancellationToken)
    {
        var recommendation = await recommendations.FindLatestActiveAsync(memberUserId, candidateUserId, cancellationToken)
            ?? throw new BusinessRuleException("matching.recommendation_not_found", "This profile is not in your recommendations.");
        recommendation.Dismiss();
        await recommendations.SaveChangesAsync(cancellationToken);
        return await ListCardsAsync(memberUserId, cancellationToken);
    }

    private async Task<IReadOnlyList<MatchRecommendationResponse>> ListCardsAsync(Guid memberUserId, CancellationToken cancellationToken)
    {
        var today = await memberStatus.KeepActiveAsync(await recommendations.ListActiveForMemberOnAsync(memberUserId, timeProvider.GetUtcNow().ToDateOnly(), cancellationToken), cancellationToken);
        var visible = await privacy.KeepVisibleAsync(memberUserId, today, cancellationToken);
        return visible.MapToResponses(await profiles.MapPublishedByUserAsync(cancellationToken), await verification.ListCurrentAsync(visible.Select(recommendation => recommendation.CandidateUserId).ToList(), cancellationToken));
    }
}
