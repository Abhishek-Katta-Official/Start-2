using Matrimony.Branch.BusinessLogicServices.Mappers;
using Matrimony.Branch.DTOs.Responses;
using Matrimony.Branch.Domain.Entities;
using Matrimony.Branch.Domain.Repositories;
using Matrimony.Branch.Domain.Rules;
using Matrimony.SharedKernel.Directory;
using Matrimony.SharedKernel.Profiles;

namespace Matrimony.Branch.BusinessLogicServices.Helpers;

public sealed class TransferDescriber(BranchAccess access, IBureauBranchRepository branches, IUserDisplayNameReader accounts, IProfileClaimReader profiles, TimeProvider timeProvider)
{
    public async Task<IReadOnlyList<BranchTransferResponse>> DescribeAsync(Guid staffUserId, IReadOnlyList<BranchTransfer> transfers, CancellationToken cancellationToken)
    {
        var people = new TransferPeople(await ListNamesAsync(transfers, cancellationToken), await ListBranchNamesAsync(transfers, cancellationToken));
        var scope = await access.ReadScopeAsync(staffUserId, cancellationToken);
        var canAnswer = await access.HoldsAsync(staffUserId, BranchPermissions.ApproveTransfer, cancellationToken);
        var canCancel = await access.HoldsAsync(staffUserId, BranchPermissions.RequestTransfer, cancellationToken);
        return transfers.Select(transfer => transfer.MapToResponse(people, ListActions(transfer, staffUserId, canAnswer && scope.CoversBranch(transfer.TenantId, transfer.ToBranchId), canCancel && scope.CoversBranch(transfer.TenantId, transfer.FromBranchId)))).ToList();
    }

    public async Task<IReadOnlyDictionary<Guid, string>> ListBranchNamesAsync(IReadOnlyList<BranchTransfer> transfers, CancellationToken cancellationToken) =>
        (await branches.ListInAnyTenantAsync(transfers.SelectMany(transfer => new[] { transfer.FromBranchId, transfer.ToBranchId }).Distinct().ToList(), cancellationToken)).ToDictionary(branch => branch.Id, branch => branch.Name);

    private IReadOnlyList<string> ListActions(BranchTransfer transfer, Guid staffUserId, bool canAnswer, bool canCancel)
    {
        if (!transfer.IsOpen || transfer.ExpiresOn <= timeProvider.GetUtcNow()) return [];
        string[] answers = !canAnswer ? [] : transfer.RequestedByUserId == staffUserId ? [TransferActions.Decline] : [TransferActions.Accept, TransferActions.Decline];
        return canCancel ? [.. answers, TransferActions.Cancel] : answers;
    }

    private async Task<IReadOnlyDictionary<Guid, string>> ListNamesAsync(IReadOnlyList<BranchTransfer> transfers, CancellationToken cancellationToken)
    {
        var members = transfers.Select(transfer => transfer.MemberUserId).Distinct().ToList();
        var userIds = members.Concat(transfers.Select(transfer => transfer.RequestedByUserId)).Concat(transfers.Select(transfer => transfer.DecidedByUserId).OfType<Guid>()).Distinct().ToList();
        var names = new Dictionary<Guid, string>(await accounts.ListDisplayNamesAsync(userIds, cancellationToken));
        foreach (var profile in await profiles.ListAsync(members, cancellationToken)) names[profile.OwnerUserId] = profile.DisplayName;
        return names;
    }
}
