using Matrimony.Branch.DTOs.Responses;

namespace Matrimony.Branch.BusinessLogicServices.Interfaces;

public interface IBureauBranchService
{
    Task<BureauBranchResponse> CreateAsync(CancellationToken cancellationToken);

    Task<BureauBranchResponse?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<BureauBranchResponse>> ListAsync(CancellationToken cancellationToken);

    Task<BureauBranchStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken);
}
