using Matrimony.Matchmaker.BusinessLogicServices.Interfaces;
using Matrimony.Matchmaker.BusinessLogicServices.Mappers;
using Matrimony.Matchmaker.DTOs.Responses;
using Matrimony.Matchmaker.Domain.Entities;
using Matrimony.Matchmaker.Domain.Enums;
using Matrimony.Matchmaker.Domain.Repositories;
using Matrimony.Matchmaker.Models.ValueObjects;

namespace Matrimony.Matchmaker.BusinessLogicServices.Services;

public sealed class MatchmakerStaffService(IMatchmakerStaffRepository repository, IMatchmakerAssignmentRepository assignments) : IMatchmakerStaffService
{
    public async Task<MatchmakerListingResponse?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await repository.FindAsync(id, cancellationToken) is { } matchmaker ? (await MapToListingsAsync([matchmaker], cancellationToken)).Single() : null;

    public async Task<IReadOnlyList<MatchmakerListingResponse>> ListActiveAsync(Guid? branchId, CancellationToken cancellationToken) =>
        await MapToListingsAsync((await repository.ListAsync(cancellationToken)).Where(matchmaker => matchmaker.IsActive && (branchId is null || matchmaker.BranchId == branchId)).ToList(), cancellationToken);

    public async Task<IReadOnlyList<MatchmakerStaffResponse>> ListRecordsAsync(CancellationToken cancellationToken) =>
        (await repository.ListAsync(cancellationToken)).Select(matchmaker => matchmaker.MapToResponse()).ToList();

    public async Task<MatchmakerStaffResponse?> FindByUserAsync(Guid userId, CancellationToken cancellationToken) =>
        (await repository.ListAsync(cancellationToken)).FirstOrDefault(entity => entity.UserId == userId && entity.Status != MatchmakerStaffStatus.Archived)?.MapToResponse();

    public async Task<MatchmakerStaffStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken)
    {
        var entities = await repository.ListAsync(cancellationToken);
        var statistics = new MatchmakerStaffStatistics(
            entities.Count,
            entities.Count(entity => entity.Status == MatchmakerStaffStatus.Active),
            entities.Count(entity => entity.Status == MatchmakerStaffStatus.Archived));
        return statistics.MapToResponse();
    }

    private async Task<IReadOnlyList<MatchmakerListingResponse>> MapToListingsAsync(IReadOnlyList<MatchmakerStaff> matchmakers, CancellationToken cancellationToken)
    {
        var caseloads = (await assignments.ListCaseloadsAsync(matchmakers.Select(matchmaker => matchmaker.Id).ToList(), cancellationToken)).ToDictionary(caseload => caseload.MatchmakerId);
        return matchmakers.Select(matchmaker => matchmaker.MapToListing(caseloads.GetValueOrDefault(matchmaker.Id))).ToList();
    }
}
