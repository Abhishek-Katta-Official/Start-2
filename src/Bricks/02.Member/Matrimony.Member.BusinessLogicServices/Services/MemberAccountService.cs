using Matrimony.Member.BusinessLogicServices.Interfaces;
using Matrimony.Member.BusinessLogicServices.Mappers;
using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.DTOs.Requests;
using Matrimony.Member.DTOs.Responses;
using Matrimony.Member.Models.ValueObjects;
using Matrimony.SharedKernel;

namespace Matrimony.Member.BusinessLogicServices.Services;

public sealed class MemberAccountService(IMemberAccountRepository repository) : IMemberAccountService
{
    public async Task<MemberAccountResponse?> FindMineAsync(Guid userId, CancellationToken cancellationToken)
    {
        var member = await repository.FindByUserAsync(userId, cancellationToken);
        return member?.MapToResponse();
    }

    public async Task<MemberAccountResponse> StartAsync(Guid userId, StartMemberRequest request, CancellationToken cancellationToken)
    {
        var profileFor = EnumReader.Read<ProfileFor>(request.ProfileFor, "Profile for");
        var member = await repository.FindByUserAsync(userId, cancellationToken);

        if (member is null)
        {
            member = MemberAccount.Start(userId, profileFor);
            repository.Add(member);
        }
        else
        {
            member.ChangeProfileFor(profileFor);
        }

        await repository.SaveChangesAsync(cancellationToken);
        return member.MapToResponse();
    }

    public async Task<MemberAccountResponse> ChoosePathAsync(Guid userId, ChoosePathRequest request, CancellationToken cancellationToken)
    {
        var member = await RequireMemberAsync(userId, cancellationToken);
        member.ChoosePath(EnumReader.Read<MatchmakingPath>(request.Path, "Path"));
        await repository.SaveChangesAsync(cancellationToken);
        return member.MapToResponse();
    }

    public async Task<MemberAccountResponse> AssignBureauAsync(Guid userId, AssignBureauRequest request, CancellationToken cancellationToken)
    {
        var member = await RequireMemberAsync(userId, cancellationToken);
        member.AssignBureau(request.BranchId, request.MatchmakerId);
        await repository.SaveChangesAsync(cancellationToken);
        return member.MapToResponse();
    }

    public async Task<IReadOnlyList<MemberAccountResponse>> ListAssignedAsync(Guid matchmakerId, CancellationToken cancellationToken)
    {
        var members = await repository.ListByMatchmakerAsync(matchmakerId, cancellationToken);
        return members.Select(member => member.MapToResponse()).ToList();
    }

    public async Task<MemberAccountResponse?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        var member = await repository.FindAsync(id, cancellationToken);
        return member?.MapToResponse();
    }

    public async Task<IReadOnlyList<MemberAccountResponse>> ListAsync(CancellationToken cancellationToken)
    {
        var members = await repository.ListAsync(cancellationToken);
        return members.Select(member => member.MapToResponse()).ToList();
    }

    public async Task<MemberAccountStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken)
    {
        var members = await repository.ListAsync(cancellationToken);
        var statistics = new MemberAccountStatistics(
            members.Count,
            members.Count(member => member.Status == MemberAccountStatus.Active),
            members.Count(member => member.Status is MemberAccountStatus.Deactivated or MemberAccountStatus.Married));
        return statistics.MapToResponse();
    }

    private async Task<MemberAccount> RequireMemberAsync(Guid userId, CancellationToken cancellationToken) =>
        await repository.FindByUserAsync(userId, cancellationToken)
        ?? throw new BusinessRuleException("member.not_started", "Start your profile first by choosing who it is for.");
}
