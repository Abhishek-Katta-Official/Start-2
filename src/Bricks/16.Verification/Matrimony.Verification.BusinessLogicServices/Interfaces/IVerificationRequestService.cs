using Matrimony.Verification.DTOs.Responses;

namespace Matrimony.Verification.BusinessLogicServices.Interfaces;

public interface IVerificationRequestService
{
    Task<VerificationRequestResponse> CreateAsync(CancellationToken cancellationToken);

    Task<VerificationRequestResponse?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<VerificationRequestResponse>> ListAsync(CancellationToken cancellationToken);

    Task<VerificationRequestStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken);
}
