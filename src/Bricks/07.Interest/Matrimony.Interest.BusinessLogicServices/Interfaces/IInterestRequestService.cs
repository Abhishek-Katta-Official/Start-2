using Matrimony.Interest.DTOs.Responses;

namespace Matrimony.Interest.BusinessLogicServices.Interfaces;

public interface IInterestRequestService
{
    Task<InterestRequestResponse> CreateAsync(CancellationToken cancellationToken);

    Task<InterestRequestResponse?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<InterestRequestResponse>> ListAsync(CancellationToken cancellationToken);

    Task<InterestRequestStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken);
}
