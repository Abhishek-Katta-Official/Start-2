using Matrimony.Search.Domain.Entities;
using Matrimony.Search.DTOs.Responses;
using Matrimony.Search.Models.ValueObjects;

namespace Matrimony.Search.BusinessLogicServices.Mappers;

public static class SavedSearchMapper
{
    public static SavedSearchResponse MapToResponse(this SavedSearch entity) =>
        new(entity.Id, entity.Status.ToString(), entity.CreatedOn);

    public static SavedSearchStatisticsResponse MapToResponse(this SavedSearchStatistics statistics) =>
        new(statistics.TotalCount, statistics.ActiveCount, statistics.ArchivedCount);
}
