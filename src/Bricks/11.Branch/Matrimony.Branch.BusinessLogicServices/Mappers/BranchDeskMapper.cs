using Matrimony.Branch.BusinessLogicServices.Helpers;
using Matrimony.Branch.DTOs.Responses;
using Matrimony.Branch.Domain.Entities;
using Matrimony.Branch.Domain.Rules;

namespace Matrimony.Branch.BusinessLogicServices.Mappers;

public static class BranchDeskMapper
{
    public static BranchDeskDetailResponse MapToDetail(this BranchFile file, BranchRights rights) =>
        new(
            file.Branch.MapToRecord(),
            file.Opening,
            file.Work.MapToResponses(file.Branch.Id),
            file.Staff.Select(person => new BranchStaffResponse(person.UserId, person.DisplayName, person.RoleCode, person.RoleName)).ToList(),
            file.History.Select(entry => entry.MapToResponse(file.Names)).ToList(),
            rights.Actions.Select(action => action.ToString()).ToList(),
            rights.CanEdit);

    private static BranchHistoryResponse MapToResponse(this BranchHistoryEntry entry, IReadOnlyDictionary<Guid, string> names) =>
        new(entry.Id, BranchHistoryActions.DescribeTitle(entry.Action), entry.Reason, entry.ActorUserId is { } actor ? names.GetValueOrDefault(actor) : null, entry.OccurredOn);
}
