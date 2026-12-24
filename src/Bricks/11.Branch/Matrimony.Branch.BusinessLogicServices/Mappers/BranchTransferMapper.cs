using Matrimony.Branch.BusinessLogicServices.Helpers;
using Matrimony.Branch.DTOs.Responses;
using Matrimony.Branch.Domain.Entities;

namespace Matrimony.Branch.BusinessLogicServices.Mappers;

public static class BranchTransferMapper
{
    private const string UnknownBranch = "Another branch";

    public static BranchTransferResponse MapToResponse(this BranchTransfer transfer, TransferPeople people, IReadOnlyList<string> actions) =>
        new(
            transfer.Id,
            transfer.MemberUserId,
            people.Names.GetValueOrDefault(transfer.MemberUserId, "Member"),
            transfer.FromBranchId,
            people.Branches.GetValueOrDefault(transfer.FromBranchId, UnknownBranch),
            transfer.ToBranchId,
            people.Branches.GetValueOrDefault(transfer.ToBranchId, UnknownBranch),
            transfer.Status.ToString(),
            transfer.Reason,
            people.Names.GetValueOrDefault(transfer.RequestedByUserId),
            transfer.RequestedOn,
            transfer.ExpiresOn,
            transfer.DecidedByUserId is { } decider ? people.Names.GetValueOrDefault(decider) : null,
            transfer.DecidedOn,
            transfer.DecisionNote,
            actions);

    public static MemberTransferResponse MapToMemberResponse(this BranchTransfer transfer, IReadOnlyDictionary<Guid, string> branches, DateTimeOffset now) =>
        new(transfer.Id, branches.GetValueOrDefault(transfer.FromBranchId, UnknownBranch), branches.GetValueOrDefault(transfer.ToBranchId, UnknownBranch), transfer.Status.ToString(), transfer.Reason, transfer.RequestedOn, transfer.ExpiresOn, transfer.IsOpen && transfer.ExpiresOn > now);
}
