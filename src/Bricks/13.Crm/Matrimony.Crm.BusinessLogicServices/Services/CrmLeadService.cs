using Matrimony.Crm.BusinessLogicServices.Interfaces;
using Matrimony.Crm.BusinessLogicServices.Mappers;
using Matrimony.Crm.Domain.Entities;
using Matrimony.Crm.Domain.Enums;
using Matrimony.Crm.Domain.Repositories;
using Matrimony.Crm.DTOs.Responses;
using Matrimony.Crm.Models.ValueObjects;

namespace Matrimony.Crm.BusinessLogicServices.Services;

public sealed class CrmLeadService(ICrmLeadRepository repository) : ICrmLeadService
{
    public async Task<CrmLeadResponse> CreateAsync(CancellationToken cancellationToken)
    {
        var entity = CrmLead.Create();
        await repository.AddAsync(entity, cancellationToken);
        return entity.MapToResponse();
    }

    public async Task<CrmLeadResponse?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await repository.FindAsync(id, cancellationToken);
        return entity?.MapToResponse();
    }

    public async Task<IReadOnlyList<CrmLeadResponse>> ListAsync(CancellationToken cancellationToken)
    {
        var entities = await repository.ListAsync(cancellationToken);
        return entities.Select(entity => entity.MapToResponse()).ToList();
    }

    public async Task<CrmLeadStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken)
    {
        var entities = await repository.ListAsync(cancellationToken);
        var statistics = new CrmLeadStatistics(
            entities.Count,
            entities.Count(entity => entity.Status == CrmLeadStatus.Active),
            entities.Count(entity => entity.Status == CrmLeadStatus.Archived));
        return statistics.MapToResponse();
    }
}
