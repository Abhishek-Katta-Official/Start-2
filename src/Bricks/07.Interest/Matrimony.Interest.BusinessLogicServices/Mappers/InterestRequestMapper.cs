using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.DTOs.Responses;
using Matrimony.Interest.Models.ValueObjects;

namespace Matrimony.Interest.BusinessLogicServices.Mappers;

public static class InterestRequestMapper
{
    public static InterestRequestResponse MapToResponse(this InterestRequest entity) =>
        new(entity.Id, entity.Status.ToString(), entity.CreatedOn);

    public static InterestRequestStatisticsResponse MapToResponse(this InterestRequestStatistics statistics) =>
        new(statistics.TotalCount, statistics.ActiveCount, statistics.ArchivedCount);
}
