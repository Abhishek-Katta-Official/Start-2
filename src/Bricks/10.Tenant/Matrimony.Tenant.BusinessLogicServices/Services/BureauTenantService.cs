using Matrimony.Tenant.BusinessLogicServices.Interfaces;
using Matrimony.Tenant.BusinessLogicServices.Mappers;
using Matrimony.Tenant.Domain.Entities;
using Matrimony.Tenant.Domain.Enums;
using Matrimony.Tenant.Domain.Repositories;
using Matrimony.Tenant.DTOs.Responses;
using Matrimony.Tenant.Models.ValueObjects;

namespace Matrimony.Tenant.BusinessLogicServices.Services;

public sealed class BureauTenantService(IBureauTenantRepository repository) : IBureauTenantService
{
    public async Task<BureauTenantResponse> CreateAsync(CancellationToken cancellationToken)
    {
        var entity = BureauTenant.Create();
        await repository.AddAsync(entity, cancellationToken);
        return entity.MapToResponse();
    }

    public async Task<BureauTenantResponse?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await repository.FindAsync(id, cancellationToken);
        return entity?.MapToResponse();
    }

    public async Task<IReadOnlyList<BureauTenantResponse>> ListAsync(CancellationToken cancellationToken)
    {
        var entities = await repository.ListAsync(cancellationToken);
        return entities.Select(entity => entity.MapToResponse()).ToList();
    }

    public async Task<BureauTenantStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken)
    {
        var entities = await repository.ListAsync(cancellationToken);
        var statistics = new BureauTenantStatistics(
            entities.Count,
            entities.Count(entity => entity.Status == BureauTenantStatus.Active),
            entities.Count(entity => entity.Status == BureauTenantStatus.Archived));
        return statistics.MapToResponse();
    }
}
