using Matrimony.Tenant.DTOs.Responses;

namespace Matrimony.Tenant.BusinessLogicServices.Interfaces;

public interface IBureauTenantService
{
    Task<BureauTenantResponse?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<BureauTenantResponse>> ListActiveAsync(CancellationToken cancellationToken);

    Task<BureauTenantStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken);
}
