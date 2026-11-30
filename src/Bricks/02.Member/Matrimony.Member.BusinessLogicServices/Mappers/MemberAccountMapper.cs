using Matrimony.Member.Domain.Entities;
using Matrimony.Member.DTOs.Responses;
using Matrimony.Member.Models.ValueObjects;

namespace Matrimony.Member.BusinessLogicServices.Mappers;

public static class MemberAccountMapper
{
    public static MemberAccountResponse MapToResponse(this MemberAccount entity) =>
        new(entity.Id, entity.Status.ToString(), entity.CreatedOn);

    public static MemberAccountStatisticsResponse MapToResponse(this MemberAccountStatistics statistics) =>
        new(statistics.TotalCount, statistics.ActiveCount, statistics.ArchivedCount);
}
