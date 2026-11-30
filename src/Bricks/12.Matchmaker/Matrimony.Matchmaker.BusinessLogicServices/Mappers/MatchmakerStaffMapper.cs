using Matrimony.Matchmaker.Domain.Entities;
using Matrimony.Matchmaker.DTOs.Responses;
using Matrimony.Matchmaker.Models.ValueObjects;

namespace Matrimony.Matchmaker.BusinessLogicServices.Mappers;

public static class MatchmakerStaffMapper
{
    public static MatchmakerStaffResponse MapToResponse(this MatchmakerStaff entity) =>
        new(entity.Id, entity.TenantId, entity.BranchId, entity.UserId, entity.DisplayName, entity.Languages, entity.YearsOfExperience, entity.Status.ToString(), entity.CreatedOn);

    public static MatchmakerStaffStatisticsResponse MapToResponse(this MatchmakerStaffStatistics statistics) =>
        new(statistics.TotalCount, statistics.ActiveCount, statistics.ArchivedCount);
}
