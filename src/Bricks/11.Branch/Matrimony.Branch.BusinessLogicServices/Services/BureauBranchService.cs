using Matrimony.Branch.BusinessLogicServices.Interfaces;
using Matrimony.Branch.BusinessLogicServices.Mappers;
using Matrimony.Branch.Domain.Entities;
using Matrimony.Branch.Domain.Enums;
using Matrimony.Branch.Domain.Repositories;
using Matrimony.Branch.DTOs.Responses;
using Matrimony.Branch.Models.ValueObjects;

namespace Matrimony.Branch.BusinessLogicServices.Services;

public sealed class BureauBranchService(IBureauBranchRepository repository) : IBureauBranchService
{
    public async Task<BureauBranchResponse> CreateAsync(CancellationToken cancellationToken)
    {
        var entity = BureauBranch.Create();
        await repository.AddAsync(entity, cancellationToken);
        return entity.MapToResponse();
    }

    public async Task<BureauBranchResponse?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await repository.FindAsync(id, cancellationToken);
        return entity?.MapToResponse();
    }

    public async Task<IReadOnlyList<BureauBranchResponse>> ListAsync(CancellationToken cancellationToken)
    {
        var entities = await repository.ListAsync(cancellationToken);
        return entities.Select(entity => entity.MapToResponse()).ToList();
    }

    public async Task<BureauBranchStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken)
    {
        var entities = await repository.ListAsync(cancellationToken);
        var statistics = new BureauBranchStatistics(
            entities.Count,
            entities.Count(entity => entity.Status == BureauBranchStatus.Active),
            entities.Count(entity => entity.Status == BureauBranchStatus.Archived));
        return statistics.MapToResponse();
    }
}
