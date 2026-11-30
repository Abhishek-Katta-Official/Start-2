using Matrimony.Crm.DTOs.Responses;

namespace Matrimony.Crm.BusinessLogicServices.Interfaces;

public interface ICrmLeadService
{
    Task<CrmLeadResponse> CreateAsync(CancellationToken cancellationToken);

    Task<CrmLeadResponse?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<CrmLeadResponse>> ListAsync(CancellationToken cancellationToken);

    Task<CrmLeadStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken);
}
