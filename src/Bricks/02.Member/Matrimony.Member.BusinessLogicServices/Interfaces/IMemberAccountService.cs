using Matrimony.Member.DTOs.Requests;
using Matrimony.Member.DTOs.Responses;

namespace Matrimony.Member.BusinessLogicServices.Interfaces;

public interface IMemberAccountService
{
    Task<MemberAccountResponse?> FindMineAsync(Guid userId, CancellationToken cancellationToken);

    Task<MemberAccountResponse> StartAsync(Guid userId, StartMemberRequest request, CancellationToken cancellationToken);

    Task<MemberAccountResponse> ChoosePathAsync(Guid userId, ChoosePathRequest request, CancellationToken cancellationToken);

    Task<MemberAccountResponse> ChangeStatusAsync(Guid userId, ChangeMemberStatusRequest request, CancellationToken cancellationToken);

    Task<MemberAccountResponse> AssignBureauAsync(Guid userId, AssignBureauRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberAccountResponse>> ListAssignedAsync(Guid matchmakerId, CancellationToken cancellationToken);

    Task<MemberAccountResponse?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberAccountResponse>> ListAsync(CancellationToken cancellationToken);

    Task<MemberAccountStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken);
}
