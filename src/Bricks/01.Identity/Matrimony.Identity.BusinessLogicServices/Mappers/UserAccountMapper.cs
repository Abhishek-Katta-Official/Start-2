using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.DTOs.Responses;
using Matrimony.Identity.Models.ValueObjects;

namespace Matrimony.Identity.BusinessLogicServices.Mappers;

public static class UserAccountMapper
{
    public static UserAccountResponse MapToResponse(this UserAccount entity) =>
        new(entity.Id, entity.Status.ToString(), entity.CreatedOn);

    public static UserAccountStatisticsResponse MapToResponse(this UserAccountStatistics statistics) =>
        new(statistics.TotalCount, statistics.ActiveCount, statistics.ArchivedCount);
}
