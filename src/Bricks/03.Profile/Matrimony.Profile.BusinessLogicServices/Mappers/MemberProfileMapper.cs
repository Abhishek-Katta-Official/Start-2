using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.DTOs.Responses;
using Matrimony.Profile.Models.ValueObjects;

namespace Matrimony.Profile.BusinessLogicServices.Mappers;

public static class MemberProfileMapper
{
    public static MemberProfileResponse MapToResponse(this MemberProfile entity) =>
        new(entity.Id, entity.Status.ToString(), entity.CreatedOn);

    public static MemberProfileStatisticsResponse MapToResponse(this MemberProfileStatistics statistics) =>
        new(statistics.TotalCount, statistics.ActiveCount, statistics.ArchivedCount);
}
