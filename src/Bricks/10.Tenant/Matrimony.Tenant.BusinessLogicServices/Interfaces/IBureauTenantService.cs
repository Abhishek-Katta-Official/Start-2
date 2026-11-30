using Matrimony.Tenant.DTOs.Responses;

namespace Matrimony.Tenant.BusinessLogicServices.Interfaces;

public interface IBureauTenantService
{
    Task<BureauTenantResponse> CreateAsync(CancellationToken cancellationToken);

    Task<BureauTenantResponse?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<BureauTenantResponse>> ListAsync(CancellationToken cancellationToken);

    Task<BureauTenantStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken);
}
