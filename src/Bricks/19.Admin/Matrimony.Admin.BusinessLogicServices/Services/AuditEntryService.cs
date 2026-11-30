using Matrimony.Admin.BusinessLogicServices.Interfaces;
using Matrimony.Admin.BusinessLogicServices.Mappers;
using Matrimony.Admin.Domain.Entities;
using Matrimony.Admin.Domain.Enums;
using Matrimony.Admin.Domain.Repositories;
using Matrimony.Admin.DTOs.Responses;
using Matrimony.Admin.Models.ValueObjects;

namespace Matrimony.Admin.BusinessLogicServices.Services;

public sealed class AuditEntryService(IAuditEntryRepository repository) : IAuditEntryService
{
    public async Task<AuditEntryResponse> CreateAsync(CancellationToken cancellationToken)
    {
        var entity = AuditEntry.Create();
        await repository.AddAsync(entity, cancellationToken);
        return entity.MapToResponse();
    }

    public async Task<AuditEntryResponse?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await repository.FindAsync(id, cancellationToken);
        return entity?.MapToResponse();
    }

    public async Task<IReadOnlyList<AuditEntryResponse>> ListAsync(CancellationToken cancellationToken)
    {
        var entities = await repository.ListAsync(cancellationToken);
        return entities.Select(entity => entity.MapToResponse()).ToList();
    }

    public async Task<AuditEntryStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken)
    {
        var entities = await repository.ListAsync(cancellationToken);
        var statistics = new AuditEntryStatistics(
            entities.Count,
            entities.Count(entity => entity.Status == AuditEntryStatus.Active),
            entities.Count(entity => entity.Status == AuditEntryStatus.Archived));
        return statistics.MapToResponse();
    }
}
