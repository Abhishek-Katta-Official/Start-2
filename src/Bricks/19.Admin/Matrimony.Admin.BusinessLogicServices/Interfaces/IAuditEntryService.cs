using Matrimony.Admin.DTOs.Responses;

namespace Matrimony.Admin.BusinessLogicServices.Interfaces;

public interface IAuditEntryService
{
    Task<AuditEntryResponse> CreateAsync(CancellationToken cancellationToken);

    Task<AuditEntryResponse?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<AuditEntryResponse>> ListAsync(CancellationToken cancellationToken);

    Task<AuditEntryStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken);
}
