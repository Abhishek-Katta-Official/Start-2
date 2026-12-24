using Matrimony.Matchmaker.DTOs.Responses;
using Matrimony.Matchmaker.Domain.Entities;
using Matrimony.Matchmaker.Domain.Rules;
using Matrimony.Matchmaker.Domain.Values;
using Matrimony.Matchmaker.Models.ValueObjects;

namespace Matrimony.Matchmaker.BusinessLogicServices.Mappers;

public static class MatchmakerStaffMapper
{
    public static MatchmakerStaffResponse MapToResponse(this MatchmakerStaff entity) =>
        new(entity.Id, entity.TenantId, entity.BranchId, entity.UserId, entity.DisplayName, entity.Languages, entity.YearsOfExperience, entity.Status.ToString(), entity.CreatedOn);

    public static MatchmakerStaffStatisticsResponse MapToResponse(this MatchmakerStaffStatistics statistics) =>
        new(statistics.TotalCount, statistics.ActiveCount, statistics.ArchivedCount);

    public static MatchmakerListingResponse MapToListing(this MatchmakerStaff entity, MatchmakerCaseload? caseload) =>
        new(entity.Id, entity.BranchId, entity.DisplayName, entity.Languages, entity.YearsOfExperience, entity.IsActive && CapacityRules.HasRoom(caseload?.ActiveCount ?? 0, entity.CapacityLimit));

    public static MatchmakerWorkloadResponse MapToWorkload(this MatchmakerStaff entity, MatchmakerCaseload caseload) =>
        new(entity.Id, entity.BranchId, entity.DisplayName, caseload.ActiveCount, entity.CapacityLimit, caseload.ChangeRequestCount);

    public static MatchmakerRecordResponse MapToRecord(this MatchmakerStaff entity, MatchmakerCaseload caseload) =>
        new(entity.Id, entity.BranchId, entity.UserId, entity.DisplayName, entity.Languages, entity.YearsOfExperience, entity.Status.ToString(), caseload.ActiveCount, entity.CapacityLimit, entity.Revision, MatchmakerRecordRules.ListActions(entity.Status).Select(action => action.ToString()).ToList());

    public static MatchmakerRecordHistoryResponse MapToHistory(this MatchmakerActivity entry, IReadOnlyDictionary<Guid, string> names) =>
        new(entry.Id, MatchmakerActivityActions.DescribeTitle(entry.Action), entry.Detail, entry.ActorUserId is { } actor ? names.GetValueOrDefault(actor) : null, entry.OccurredOn);
}
