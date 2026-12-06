using Matrimony.Tenant.BusinessLogicServices.Interfaces;
using Matrimony.Tenant.BusinessLogicServices.Mappers;
using Matrimony.Tenant.Domain.Enums;
using Matrimony.Tenant.Domain.Repositories;
using Matrimony.Tenant.DTOs.Responses;

namespace Matrimony.Tenant.BusinessLogicServices.Services;

public sealed class BureauTenantService(IBureauTenantRepository repository) : IBureauTenantService
{
    public async Task<BureauTenantResponse?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        (await repository.FindAsync(id, cancellationToken))?.MapToResponse();

    public async Task<IReadOnlyList<BureauTenantResponse>> ListActiveAsync(CancellationToken cancellationToken) =>
        (await repository.ListAsync(BureauTenantStatus.Active, cancellationToken)).Select(entity => entity.MapToResponse()).ToList();

    public async Task<BureauTenantStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        (await repository.ListAsync(null, cancellationToken)).MapToStatistics().MapToResponse();
}
