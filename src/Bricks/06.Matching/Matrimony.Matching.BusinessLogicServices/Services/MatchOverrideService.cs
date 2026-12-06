using Matrimony.Matching.BusinessLogicServices.Helpers;
using Matrimony.Matching.BusinessLogicServices.Interfaces;
using Matrimony.Matching.BusinessLogicServices.Mappers;
using Matrimony.Matching.Domain.Repositories;
using Matrimony.Matching.DTOs.Requests;
using Matrimony.Matching.DTOs.Responses;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Matching.BusinessLogicServices.Services;

public sealed class MatchOverrideService(
    IMatchOverrideRepository overrides,
    IMatchProfileSource profiles,
    IMatchRecalculationService recalculation,
    MatchPrivacyGuard privacy) : IMatchOverrideService
{
    public async Task<MatchOverrideResponse> AddAsync(Guid matchmakerUserId, MatchOverrideRequest request, CancellationToken cancellationToken)
    {
        await profiles.RequirePublishedAsync(request.MemberUserId, cancellationToken);
        var candidate = await profiles.RequirePublishedAsync(request.CandidateUserId, cancellationToken);
        var saved = await overrides.ReplaceAsync(await privacy.RequireAllowedAsync(request.MapToEntity(matchmakerUserId), cancellationToken), cancellationToken);
        await recalculation.RecalculateForAsync(request.MemberUserId, cancellationToken);
        return saved.MapToResponse(candidate);
    }

    public async Task<IReadOnlyList<MatchOverrideResponse>> ListForMemberAsync(Guid memberUserId, CancellationToken cancellationToken)
    {
        var saved = await overrides.ListForMemberAsync(memberUserId, cancellationToken);
        return saved.MapToResponses(await profiles.MapPublishedByUserAsync(cancellationToken));
    }

    public async Task RemoveAsync(Guid id, CancellationToken cancellationToken)
    {
        var existing = await overrides.RequireAsync(id, cancellationToken);
        overrides.Remove(existing);
        await overrides.SaveChangesAsync(cancellationToken);
        await recalculation.RecalculateForAsync(existing.MemberUserId, cancellationToken);
    }
}
