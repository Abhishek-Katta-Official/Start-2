using Matrimony.Matchmaker.BusinessLogicServices.Mappers;
using Matrimony.Matchmaker.DTOs.Requests;
using Matrimony.Matchmaker.Domain.Repositories;
using Matrimony.Matchmaker.Domain.Rules;
using Matrimony.Matchmaker.Domain.Values;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Matchmaker.BusinessLogicServices.Helpers;

public sealed class DeskAssigner(DeskAccess access, IMatchmakerStaffRepository staffRecords, IMemberPlacementReader placements, AssignmentWriter writer)
{
    public async Task AssignAsync(MatchmakerServiceActor staff, AssignMatchmakerRequest request, CancellationToken cancellationToken)
    {
        await access.EnsureForMemberAsync(staff, MatchmakerPermissions.AssignmentManage, cancellationToken);
        await access.EnsureCoversAsync(staff.UserId, await staffRecords.FindInAnyTenantAsync(request.MatchmakerId, cancellationToken) ?? throw MatchmakerErrors.NotFound(), cancellationToken);
        await writer.AssignAsync(request.MapToOrder(staff, (await placements.ReadAsync(staff.MemberUserId, cancellationToken)).BranchId), cancellationToken);
    }
}
