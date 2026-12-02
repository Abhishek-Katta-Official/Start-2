using Matrimony.Profile.BusinessLogicServices.Helpers;
using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.BusinessLogicServices.Mappers;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.DTOs.Requests;
using Matrimony.Profile.DTOs.Responses;

namespace Matrimony.Profile.BusinessLogicServices.Services;

public sealed class MemberProfileService(IMemberProfileRepository repository, ProfileSearchAccessGuard searchGuard, ProfileClock clock) : IMemberProfileService
{
    private static readonly IReadOnlyList<MemberProfileStatus> StaffSearchStatuses = Enum.GetValues<MemberProfileStatus>().Where(status => status != MemberProfileStatus.Archived).ToList();

    public async Task<ProfileSearchResponse> SearchAsync(Guid userId, ProfileSearchRequest request, CancellationToken cancellationToken)
    {
        await searchGuard.EnsureCanSearchAsync(userId, request, cancellationToken);
        return await RunSearchAsync(request, [MemberProfileStatus.Published], userId, cancellationToken);
    }

    public Task<ProfileSearchResponse> SearchAsStaffAsync(ProfileSearchRequest request, CancellationToken cancellationToken) =>
        RunSearchAsync(request, StaffSearchStatuses, null, cancellationToken);

    public async Task<ProfileCardResponse?> FindCardAsync(Guid id, bool includeUnpublished, CancellationToken cancellationToken) =>
        await repository.FindAsync(id, cancellationToken) is { } profile && (includeUnpublished || profile.IsDiscoverable)
            ? profile.MapToCard(clock.Today)
            : null;

    public async Task<IReadOnlyList<ProfileCardResponse>> ListAsync(CancellationToken cancellationToken) =>
        (await repository.ListAsync(cancellationToken)).MapToCards(clock.Today);

    public async Task<MemberProfileStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        (await repository.ListAsync(cancellationToken)).MapToStatistics().MapToResponse();

    private async Task<ProfileSearchResponse> RunSearchAsync(ProfileSearchRequest request, IReadOnlyList<MemberProfileStatus> statuses, Guid? excludedOwnerUserId, CancellationToken cancellationToken)
    {
        var criteria = ProfileSearchCriteriaFactory.Create(request, statuses, excludedOwnerUserId, clock.Today);
        var ranked = (await repository.SearchAsync(criteria, cancellationToken)).Rank(request);
        return ranked.MapToSearchResponse(request.ReadPage(), request.ReadPageSize(), clock.Today);
    }
}
