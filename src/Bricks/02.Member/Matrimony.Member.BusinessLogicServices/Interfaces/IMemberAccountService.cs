using Matrimony.Member.DTOs.Requests;
using Matrimony.Member.DTOs.Responses;

namespace Matrimony.Member.BusinessLogicServices.Interfaces;

public interface IMemberAccountService
{
    Task<MemberAccountResponse?> FindMineAsync(Guid userId, CancellationToken cancellationToken);

    Task<MemberAccountResponse?> FindForStaffAsync(Guid actorUserId, Guid userId, CancellationToken cancellationToken);

    Task<MemberAccountResponse> StartAsync(Guid actorUserId, Guid userId, StartMemberRequest request, CancellationToken cancellationToken);

    Task<MemberAccountResponse> ChoosePathAsync(Guid userId, ChoosePathRequest request, CancellationToken cancellationToken);

    Task<MemberAccountResponse> AssignBureauAsync(Guid actorUserId, Guid userId, AssignBureauRequest request, CancellationToken cancellationToken);

    Task<MemberAccountResponse> ChangeStatusAsync(Guid actorUserId, Guid userId, ChangeMemberStatusRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberAccountResponse>> ListAssignedAsync(Guid actorUserId, Guid matchmakerId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberAccountResponse>> ListAsync(Guid actorUserId, CancellationToken cancellationToken);

    Task<MemberAccountStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken);

    Task<MemberDetailsResponse> FindDetailsAsync(Guid actorUserId, Guid memberId, CancellationToken cancellationToken);

    Task<MemberDetailsResponse> FindByNumberAsync(Guid actorUserId, string memberNumber, CancellationToken cancellationToken);

    Task<IReadOnlyList<MyMembershipResponse>> ListMyMembershipsAsync(Guid actorUserId, CancellationToken cancellationToken);

    Task<MemberDetailsResponse> UpdateAsync(Guid actorUserId, Guid memberId, UpdateMemberRequest request, CancellationToken cancellationToken);

    Task<MemberSearchResponse> SearchAsync(Guid actorUserId, MemberSearchRequest request, CancellationToken cancellationToken);

    MemberOptionsResponse ReadOptions();
}
