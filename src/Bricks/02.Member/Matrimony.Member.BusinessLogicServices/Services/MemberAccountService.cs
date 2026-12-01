using Matrimony.Member.BusinessLogicServices.Helpers;
using Matrimony.Member.BusinessLogicServices.Interfaces;
using Matrimony.Member.BusinessLogicServices.Mappers;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.DTOs.Requests;
using Matrimony.Member.DTOs.Responses;
using Matrimony.SharedKernel;

namespace Matrimony.Member.BusinessLogicServices.Services;

public sealed class MemberAccountService(IMemberAccountRepository repository) : IMemberAccountService
{
    public async Task<MemberAccountResponse?> FindMineAsync(Guid userId, CancellationToken cancellationToken) =>
        (await repository.FindByUserAsync(userId, cancellationToken))?.MapToResponse();

    public async Task<MemberAccountResponse> StartAsync(Guid userId, StartMemberRequest request, CancellationToken cancellationToken)
    {
        var profileFor = EnumReader.Read<ProfileFor>(request.ProfileFor, "Profile for");
        var member = await repository.FindOrStartAsync(userId, profileFor, cancellationToken);
        member.ChangeProfileFor(profileFor);
        return (await repository.SaveAsync(member, cancellationToken)).MapToResponse();
    }

    public async Task<MemberAccountResponse> ChoosePathAsync(Guid userId, ChoosePathRequest request, CancellationToken cancellationToken)
    {
        var member = await repository.RequireByUserAsync(userId, cancellationToken);
        member.ChoosePath(EnumReader.Read<MatchmakingPath>(request.Path, "Path"));
        return (await repository.SaveAsync(member, cancellationToken)).MapToResponse();
    }

    public async Task<MemberAccountResponse> AssignBureauAsync(Guid userId, AssignBureauRequest request, CancellationToken cancellationToken)
    {
        var member = await repository.RequireByUserAsync(userId, cancellationToken);
        member.AssignBureau(request.BranchId, request.MatchmakerId);
        return (await repository.SaveAsync(member, cancellationToken)).MapToResponse();
    }

    public async Task<MemberAccountResponse> ChangeStatusAsync(Guid userId, ChangeMemberStatusRequest request, CancellationToken cancellationToken)
    {
        var member = await repository.RequireByUserAsync(userId, cancellationToken);
        member.ChangeStatus(EnumReader.Read<MemberAccountStatus>(request.Status, "Status"));
        return (await repository.SaveAsync(member, cancellationToken)).MapToResponse();
    }

    public async Task<IReadOnlyList<MemberAccountResponse>> ListAssignedAsync(Guid matchmakerId, CancellationToken cancellationToken) =>
        (await repository.ListByMatchmakerAsync(matchmakerId, cancellationToken)).MapToResponses();

    public async Task<MemberAccountResponse?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        (await repository.FindAsync(id, cancellationToken))?.MapToResponse();

    public async Task<IReadOnlyList<MemberAccountResponse>> ListAsync(CancellationToken cancellationToken) =>
        (await repository.ListAsync(cancellationToken)).MapToResponses();

    public async Task<MemberAccountStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        (await repository.ListAsync(cancellationToken)).MapToStatistics().MapToResponse();
}
