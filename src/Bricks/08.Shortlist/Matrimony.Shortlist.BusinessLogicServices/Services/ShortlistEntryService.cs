using Matrimony.Shortlist.BusinessLogicServices.Interfaces;
using Matrimony.Shortlist.BusinessLogicServices.Mappers;
using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Enums;
using Matrimony.Shortlist.Domain.Repositories;
using Matrimony.Shortlist.DTOs.Responses;
using Matrimony.Shortlist.Models.ValueObjects;

namespace Matrimony.Shortlist.BusinessLogicServices.Services;

public sealed class ShortlistEntryService(IShortlistEntryRepository repository) : IShortlistEntryService
{
    public async Task<ShortlistEntryResponse> CreateAsync(CancellationToken cancellationToken)
    {
        var entity = ShortlistEntry.Create();
        await repository.AddAsync(entity, cancellationToken);
        return entity.MapToResponse();
    }

    public async Task<ShortlistEntryResponse?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await repository.FindAsync(id, cancellationToken);
        return entity?.MapToResponse();
    }

    public async Task<IReadOnlyList<ShortlistEntryResponse>> ListAsync(CancellationToken cancellationToken)
    {
        var entities = await repository.ListAsync(cancellationToken);
        return entities.Select(entity => entity.MapToResponse()).ToList();
    }

    public async Task<ShortlistEntryStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken)
    {
        var entities = await repository.ListAsync(cancellationToken);
        var statistics = new ShortlistEntryStatistics(
            entities.Count,
            entities.Count(entity => entity.Status == ShortlistEntryStatus.Active),
            entities.Count(entity => entity.Status == ShortlistEntryStatus.Archived));
        return statistics.MapToResponse();
    }
}
