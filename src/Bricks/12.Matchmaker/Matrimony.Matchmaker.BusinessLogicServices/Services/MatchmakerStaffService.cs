using Matrimony.Matchmaker.BusinessLogicServices.Interfaces;
using Matrimony.Matchmaker.BusinessLogicServices.Mappers;
using Matrimony.Matchmaker.Domain.Entities;
using Matrimony.Matchmaker.Domain.Enums;
using Matrimony.Matchmaker.Domain.Repositories;
using Matrimony.Matchmaker.DTOs.Responses;
using Matrimony.Matchmaker.Models.ValueObjects;

namespace Matrimony.Matchmaker.BusinessLogicServices.Services;

public sealed class MatchmakerStaffService(IMatchmakerStaffRepository repository) : IMatchmakerStaffService
{
    public async Task<MatchmakerStaffResponse> CreateAsync(CancellationToken cancellationToken)
    {
        var entity = MatchmakerStaff.Create();
        await repository.AddAsync(entity, cancellationToken);
        return entity.MapToResponse();
    }

    public async Task<MatchmakerStaffResponse?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await repository.FindAsync(id, cancellationToken);
        return entity?.MapToResponse();
    }

    public async Task<IReadOnlyList<MatchmakerStaffResponse>> ListAsync(CancellationToken cancellationToken)
    {
        var entities = await repository.ListAsync(cancellationToken);
        return entities.Select(entity => entity.MapToResponse()).ToList();
    }

    public async Task<MatchmakerStaffStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken)
    {
        var entities = await repository.ListAsync(cancellationToken);
        var statistics = new MatchmakerStaffStatistics(
            entities.Count,
            entities.Count(entity => entity.Status == MatchmakerStaffStatus.Active),
            entities.Count(entity => entity.Status == MatchmakerStaffStatus.Archived));
        return statistics.MapToResponse();
    }
}
