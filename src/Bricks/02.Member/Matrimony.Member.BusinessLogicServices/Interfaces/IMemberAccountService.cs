using Matrimony.Member.DTOs.Responses;

namespace Matrimony.Member.BusinessLogicServices.Interfaces;

public interface IMemberAccountService
{
    Task<MemberAccountResponse> CreateAsync(CancellationToken cancellationToken);

    Task<MemberAccountResponse?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberAccountResponse>> ListAsync(CancellationToken cancellationToken);

    Task<MemberAccountStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken);
}
