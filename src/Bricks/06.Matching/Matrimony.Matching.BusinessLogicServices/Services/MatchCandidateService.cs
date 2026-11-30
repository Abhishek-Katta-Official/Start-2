using Matrimony.Matching.BusinessLogicServices.Interfaces;
using Matrimony.Matching.BusinessLogicServices.Mappers;
using Matrimony.Matching.Domain.Entities;
using Matrimony.Matching.Domain.Enums;
using Matrimony.Matching.Domain.Repositories;
using Matrimony.Matching.DTOs.Responses;
using Matrimony.Matching.Models.ValueObjects;

namespace Matrimony.Matching.BusinessLogicServices.Services;

public sealed class MatchCandidateService(IMatchCandidateRepository repository) : IMatchCandidateService
{
    public async Task<MatchCandidateResponse> CreateAsync(CancellationToken cancellationToken)
    {
        var entity = MatchCandidate.Create();
        await repository.AddAsync(entity, cancellationToken);
        return entity.MapToResponse();
    }

    public async Task<MatchCandidateResponse?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await repository.FindAsync(id, cancellationToken);
        return entity?.MapToResponse();
    }

    public async Task<IReadOnlyList<MatchCandidateResponse>> ListAsync(CancellationToken cancellationToken)
    {
        var entities = await repository.ListAsync(cancellationToken);
        return entities.Select(entity => entity.MapToResponse()).ToList();
    }

    public async Task<MatchCandidateStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken)
    {
        var entities = await repository.ListAsync(cancellationToken);
        var statistics = new MatchCandidateStatistics(
            entities.Count,
            entities.Count(entity => entity.Status == MatchCandidateStatus.Active),
            entities.Count(entity => entity.Status == MatchCandidateStatus.Archived));
        return statistics.MapToResponse();
    }
}
